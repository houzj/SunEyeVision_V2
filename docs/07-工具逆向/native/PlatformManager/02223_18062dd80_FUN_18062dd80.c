
int FUN_18062dd80(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puStack_20;
  undefined8 uStack_18;
  
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807e2658,&UNK_1807e2520,0x19a7);
  }
  *(undefined4 *)(param_1 + 0x7fc38) = 2;
  uStack_18 = 0;
  puStack_20 = (undefined8 *)FUN_1805a18b0();
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar4 = FUN_1805f19f0(0x180879580,1,&puStack_20);
  if (iVar4 == 0) {
    iVar4 = 0;
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807cc748,&UNK_1807e2520,0x19ab,&UNK_1807e25c8);
    }
  }
  puVar2 = puStack_20;
  puVar1 = (undefined8 *)*puStack_20;
  *puStack_20 = puStack_20;
  puStack_20[1] = puStack_20;
  while (puVar1 != puVar2) {
    puVar1 = (undefined8 *)*puVar1;
    __3_YAXPEAX_Z();
  }
  __3_YAXPEAX_Z(puVar2);
  return iVar4;
}

