
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bc910(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined1 auStack_b8 [32];
  undefined1 auStack_98 [4];
  undefined4 uStack_94;
  undefined8 uStack_90;
  undefined1 auStack_88 [16];
  undefined1 auStack_78 [16];
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uStack_94 = 0;
  plVar2 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_78);
  lVar1 = *plVar2;
  plVar2 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,auStack_88);
  if (*plVar2 != lVar1) {
    auStack_98[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_68,3,&UNK_180762470,0x43);
    uStack_94 = 1;
    plVar2 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,auStack_88);
    uVar5 = *(undefined8 *)(*plVar2 + 8);
    uVar4 = *(undefined8 *)(lVar1 + 8);
    uVar3 = FUN_1806e5700(uVar3,&UNK_1807624b0);
    uVar3 = FUN_1806e5700(uVar3,&UNK_1807624e8);
    uVar4 = FUN_1806e5640(uVar3,uVar4);
    uVar4 = FUN_1806e5700(uVar4,&UNK_180762528);
    uVar5 = FUN_1806e5640(uVar4,uVar5);
    func_0x0001806e5630(auStack_98,uVar5);
    FUN_1806e55d0(auStack_68);
  }
  FUN_1806f4c60(param_2,param_1);
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

