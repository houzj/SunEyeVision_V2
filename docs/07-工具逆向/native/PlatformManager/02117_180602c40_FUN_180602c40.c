
int FUN_180602c40(longlong param_1)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 auStack_20 [24];
  
  if (param_1 == 0) {
    iVar3 = 0;
  }
  else {
    uVar4 = FUN_180602240(param_1,auStack_20);
    uVar1 = *(undefined4 *)(param_1 + 0x7fc18);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar3 = FUN_1805d3570(0x180879580,uVar4,uVar1);
    if (iVar3 != 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807ddde8,&UNK_1807dde28,0xf7);
      }
    }
    *(int *)(param_1 + 0x7fc9c) = iVar3;
  }
  return iVar3;
}

