package enumerated;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.util.Iterator;
import java.util.NoSuchElementException;

public class PostOfficeChecks {
    public static void main(String[] args) {
        String[] lines = output(() -> PostOffice.main(new String[0])).split("\\R");
        require(lines.length == 30, "Expected ten letters with one outcome each, got " + lines.length + " lines");
        for (int i = 0; i < lines.length; i += 3) {
            String mail = lines[i].split(",", 2)[0];
            require(!lines[i].contains("null"), "Incomplete mail: " + lines[i]);
            require(lines[i + 1].contains(mail) && lines[i + 2].equals("*****"), "Missing outcome for " + mail);
        }

        checkHandlers();
        checkGenerator();
        System.out.println("Post office checks passed.");
    }

    private static void checkHandlers() {
        Mail mail = new Mail();
        mail.generalDelivery = Mail.GeneralDelivery.YES;
        mail.scannability = Mail.Scannability.YES1;
        mail.readability = Mail.Readability.YES1;
        mail.address = Mail.Address.OK1;
        mail.returnAddress = Mail.ReturnAddress.OK1;
        expectOutcome(mail, "Using general delivery for " + mail);
        mail.generalDelivery = Mail.GeneralDelivery.NO1;
        expectOutcome(mail, "Delivering " + mail + " automatically");
        mail.scannability = Mail.Scannability.UNSCANNABLE;
        expectOutcome(mail, "Delivering " + mail + " normally");
        mail.readability = Mail.Readability.ILLEGIBLE;
        expectOutcome(mail, "Returning " + mail + " to sender");

        mail.scannability = Mail.Scannability.YES1;
        mail.readability = Mail.Readability.YES1;
        mail.address = Mail.Address.INCORRECT;
        expectOutcome(mail, "Returning " + mail + " to sender");
        mail.returnAddress = Mail.ReturnAddress.MISSING;
        expectOutcome(mail, mail + " is a dead letter");
    }

    private static void checkGenerator() {
        Iterable<Mail> mails = Mail.generator(2);
        Iterator<Mail> first = mails.iterator();
        Iterator<Mail> second = mails.iterator();
        require(first.hasNext() && first.hasNext(), "hasNext consumed a letter");
        Mail a = first.next();
        Mail b = second.next();
        require(first.hasNext() && second.hasNext(), "Iterators must have independent positions");
        require(first.next() != a && second.next() != b, "Expected new letters");
        expectExhausted(first);
        expectExhausted(second);
        expectExhausted(Mail.generator(0).iterator());
    }

    private static void expectExhausted(Iterator<Mail> iterator) {
        require(!iterator.hasNext(), "Iterator has extra letters");
        try {
            iterator.next();
            throw new AssertionError("Exhausted iterator returned a letter");
        } catch (NoSuchElementException expected) {
            // Iterator.next() reports exhaustion independently of hasNext().
        }
    }

    private static void expectOutcome(Mail mail, String expected) {
        String actual = output(() -> PostOffice.handle(mail)).trim();
        require(actual.equals(expected), "Expected '" + expected + "', got '" + actual + "'");
    }

    private static String output(Runnable action) {
        ByteArrayOutputStream bytes = new ByteArrayOutputStream();
        PrintStream original = System.out;
        try (PrintStream captured = new PrintStream(bytes)) {
            System.setOut(captured);
            action.run();
        } finally {
            System.setOut(original);
        }
        return bytes.toString();
    }

    private static void require(boolean condition, String message) {
        if (!condition) throw new AssertionError(message);
    }
}
