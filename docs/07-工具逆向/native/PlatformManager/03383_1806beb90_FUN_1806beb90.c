
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806beb90(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong *plVar4;
  longlong *plVar5;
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
    uVar3 = func_0x0001806e5510(auStack_48,3,&UNK_1807622b0,0xf0);
    uStack_54 = 1;
    uVar3 = FUN_1806e5700(uVar3,&UNK_1807622f8);
    func_0x0001806e5630(auStack_58,uVar3);
    FUN_1806e55d0(auStack_48);
  }
  plVar4 = (longlong *)FUN_1806fcda0(param_4);
  plVar5 = (longlong *)FUN_1806fcda0(param_2);
  if (plVar5 != plVar4) {
    if (*plVar4 == *plVar5) {
      lVar2 = plVar5[2];
      plVar5[2] = plVar4[2];
      plVar4[2] = lVar2;
      lVar2 = plVar5[1];
      *(int *)(plVar5 + 1) = (int)plVar4[1];
      *(int *)(plVar4 + 1) = (int)lVar2;
      uVar1 = *(undefined4 *)((longlong)plVar5 + 0xc);
      *(undefined4 *)((longlong)plVar5 + 0xc) = *(undefined4 *)((longlong)plVar4 + 0xc);
      *(undefined4 *)((longlong)plVar4 + 0xc) = uVar1;
    }
    else {
      FUN_1806b9f10(plVar5,plVar4);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

