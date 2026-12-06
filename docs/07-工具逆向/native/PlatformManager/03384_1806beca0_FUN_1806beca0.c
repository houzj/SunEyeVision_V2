
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806beca0(longlong param_1,longlong *param_2,longlong param_3,longlong *param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  undefined4 uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  if (param_1 != param_3) {
    auStack_58[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_48,3,&UNK_1807622b0,0x166);
    uStack_54 = 1;
    uVar3 = FUN_1806e5700(uVar3,&UNK_1807622f8);
    func_0x0001806e5630(auStack_58,uVar3);
    FUN_1806e55d0(auStack_48);
  }
  if (param_2 != param_4) {
    if (*param_4 == *param_2) {
      lVar2 = param_2[2];
      param_2[2] = param_4[2];
      param_4[2] = lVar2;
      lVar2 = param_2[1];
      *(int *)(param_2 + 1) = (int)param_4[1];
      *(int *)(param_4 + 1) = (int)lVar2;
      uVar1 = *(undefined4 *)((longlong)param_2 + 0xc);
      *(undefined4 *)((longlong)param_2 + 0xc) = *(undefined4 *)((longlong)param_4 + 0xc);
      *(undefined4 *)((longlong)param_4 + 0xc) = uVar1;
    }
    else {
      FUN_1806b9f10(param_2,param_4);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

