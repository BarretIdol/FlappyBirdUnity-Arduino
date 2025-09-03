//www.elegoo.com
//2016.12.08

int ledPin = 5;
int buttonBpin = 8;
bool state = false;

byte leds = 0;

void setup() 
{
  Serial.begin(9600);
  pinMode(ledPin, OUTPUT);
 // pinMode(buttonApin, INPUT_PULLUP);  
  pinMode(buttonBpin, INPUT_PULLUP);  
}

void loop() 
{
  if (digitalRead(buttonBpin) == LOW)
  {
    Serial.write(1);
    Serial.flush();
    delay(20);
  }
  
}
