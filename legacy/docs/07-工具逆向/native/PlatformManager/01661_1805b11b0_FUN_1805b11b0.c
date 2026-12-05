
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b11b0(longlong *param_1,undefined8 param_2,undefined8 *param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 ***pppuVar5;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_38;
  undefined8 **appuStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uStack_48 = 0x51f;
    FUN_18057a4b0(uVar3,2,&UNK_1807cd440,&UNK_1807cf4c8);
  }
  (**(code **)(*param_1 + 0x50))(param_1);
  lVar4 = FUN_180582280(param_3,&UNK_1807c9634,0xffffffffffffffff,1);
  if (lVar4 == -1) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_48 = 0x524;
      FUN_18057a4b0(uVar3,4,&UNK_1807cd480,&UNK_1807cf4c8);
    }
  }
  else {
    FUN_1805815f0(param_3,appuStack_30,lVar4 + 1,0xffffffffffffffff);
    pppuVar5 = appuStack_30;
    if (0xf < uStack_18) {
      pppuVar5 = (undefined8 ***)appuStack_30[0];
    }
    uVar2 = atoi(pppuVar5);
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805f0470(0x180879580,uVar2,param_3);
    if (0xf < uStack_18) {
      __3_YAXPEAX_Z(appuStack_30[0]);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

