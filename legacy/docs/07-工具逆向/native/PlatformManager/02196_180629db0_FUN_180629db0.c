
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180629db0(undefined8 param_1,longlong param_2,ulonglong param_3,ulonglong *param_4)

{
  char cVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  undefined8 ***pppuVar4;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  ulonglong uStack_60;
  ulonglong uStack_58;
  undefined8 uStack_48;
  undefined8 **appuStack_40 [2];
  longlong lStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    uStack_68 = 0x16a7;
    FUN_18057a4b0(uVar2,2,&UNK_1807e1aa8,&UNK_1807e1998);
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805eba40(0x180879580,appuStack_40);
  uVar3 = lStack_30 + 4;
  if (param_3 < uVar3) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_68 = 0x16ac;
      uStack_60 = param_3;
      uStack_58 = uVar3;
      FUN_18057a4b0(uVar2,4,&UNK_1807e17c0,&UNK_1807e1998);
    }
    *param_4 = uVar3;
  }
  else {
    pppuVar4 = appuStack_40;
    if (0xf < uStack_28) {
      pppuVar4 = (undefined8 ***)appuStack_40[0];
    }
    _snprintf(param_2,param_3 - 1,&UNK_1807e12b0,pppuVar4);
    uVar3 = 0xffffffffffffffff;
    do {
      uVar3 = uVar3 + 1;
    } while (*(char *)(param_2 + uVar3) != '\0');
    *param_4 = uVar3;
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(appuStack_40[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

