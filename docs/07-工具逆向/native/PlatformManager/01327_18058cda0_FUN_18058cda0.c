
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058cda0(undefined8 param_1)

{
  int iVar1;
  undefined8 ***pppuVar2;
  undefined1 auStack_78 [32];
  undefined8 uStack_58;
  undefined8 **appuStack_50 [3];
  ulonglong uStack_38;
  undefined8 **appuStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  FUN_180583420(appuStack_30,param_1,&UNK_1807ca7c8);
  pppuVar2 = appuStack_30;
  if (7 < uStack_18) {
    pppuVar2 = (undefined8 ***)appuStack_30[0];
  }
  FUN_18058d1f0(appuStack_50,pppuVar2);
  pppuVar2 = appuStack_50;
  if (7 < uStack_38) {
    pppuVar2 = (undefined8 ***)appuStack_50[0];
  }
  iVar1 = _waccess(pppuVar2,0);
  if (iVar1 == -1) {
    if (7 < uStack_38) {
      __3_YAXPEAX_Z(appuStack_50[0]);
    }
  }
  else if (7 < uStack_38) {
    __3_YAXPEAX_Z(appuStack_50[0]);
  }
  if (7 < uStack_18) {
    __3_YAXPEAX_Z(appuStack_30[0]);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

