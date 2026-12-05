
void FUN_1805a59b0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  int iVar1;
  
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar1 = FUN_1805ea5a0(0x180879580,param_2);
  if (iVar1 == 0) {
    FUN_1805eab10(0x180879580,param_3);
  }
  return;
}

