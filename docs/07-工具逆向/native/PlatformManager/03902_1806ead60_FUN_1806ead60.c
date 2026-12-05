
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ead60(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4,
                  longlong param_5)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined1 auStack_78 [32];
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  cVar1 = func_0x0001806e3890(param_3);
  if (cVar1 == '\0') {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180769058,&UNK_180769020);
  }
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  FUN_180577de0(&uStack_50,&UNK_1807e7858,5);
  lVar2 = FUN_1806d5a70(*(undefined8 *)(param_3 + 0x68),&uStack_50);
  *(undefined4 *)(param_5 + 8) =
       *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar2 + 0x3c) * 4);
  if (0xf < uStack_38) {
    func_0x000180745cac(CONCAT71(uStack_4f,uStack_50));
  }
  plVar3 = (longlong *)func_0x0001806e6830(param_1,param_2,param_3);
  (**(code **)(*plVar3 + 0x10))(plVar3,param_4,param_5);
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_78);
  return;
}

