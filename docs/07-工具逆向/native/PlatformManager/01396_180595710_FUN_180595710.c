
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180595710(longlong param_1)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 ****ppppuVar4;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined8 ***pppuStack_60;
  undefined4 uStack_58;
  undefined8 uStack_48;
  undefined8 ***apppuStack_40 [2];
  longlong lStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805eba40(0x180879580,apppuStack_40);
  if (lStack_30 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_68 = 0x1cf;
      FUN_18057a4b0(uVar3,4,&UNK_1807cc110,&UNK_1807cc130);
    }
  }
  else {
    if ((undefined8 ****)(param_1 + 0x110) != apppuStack_40) {
      FUN_180577f30((undefined8 ****)(param_1 + 0x110),apppuStack_40,0,0xffffffffffffffff);
    }
    uVar2 = FUN_1805920a0();
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      ppppuVar4 = apppuStack_40;
      if (0xf < uStack_28) {
        ppppuVar4 = (undefined8 ****)apppuStack_40[0];
      }
      uVar3 = FUN_18057a310();
      uStack_68 = 0x1d5;
      pppuStack_60 = ppppuVar4;
      uStack_58 = uVar2;
      FUN_18057a4b0(uVar3,2,&UNK_1807cc158,&UNK_1807cc130);
    }
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(apppuStack_40[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

