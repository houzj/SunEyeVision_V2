
int FUN_18062dec0(longlong param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807e2608,&UNK_1807e2628,0x19b1);
  }
  *(undefined4 *)(param_1 + 0x7fc38) = 1;
  FUN_18062da40();
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar2 = FUN_1805f1c20(0x180879580);
  if (iVar2 == 0) {
    iVar2 = 0;
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e2628,0x19b5,&UNK_1807e25e8);
    }
  }
  return iVar2;
}

