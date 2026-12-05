
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c9e50(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  longlong *plVar1;
  undefined8 uVar2;
  longlong lVar3;
  int iVar4;
  undefined1 auStack_e8 [32];
  undefined1 auStack_c8 [16];
  int iStack_b8;
  undefined4 uStack_b4;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  longlong lStack_a8;
  undefined1 *puStack_a0;
  undefined8 uStack_98;
  undefined1 auStack_90 [16];
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined1 auStack_60 [56];
  ulonglong uStack_28;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  iStack_b8 = 0;
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  FUN_180577de0(&uStack_80,&UNK_180766ec0,0x14);
  plVar1 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,auStack_90);
  lStack_a8 = *plVar1;
  plVar1 = *(longlong **)(*(longlong *)(lStack_a8 + 0x10) + 0x98);
  puStack_a0 = &uStack_80;
  if (0xf < uStack_68) {
    puStack_a0 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
  }
  FUN_1806e3a00(plVar1,&iStack_b8,&lStack_a8);
  lVar3 = CONCAT44(uStack_b4,iStack_b8);
  iVar4 = iRam000000018085cdd0;
  uStack_b4 = uRam000000018085cdd4;
  uStack_b0 = uRam000000018085cdd8;
  uStack_ac = uRam000000018085cddc;
  if ((lVar3 != *plVar1) && ((int *)(lVar3 + 0x20) != (int *)0x0)) {
    iVar4 = *(int *)(lVar3 + 0x20);
    uStack_b4 = *(undefined4 *)(lVar3 + 0x24);
    uStack_b0 = *(undefined4 *)(lVar3 + 0x28);
    uStack_ac = *(undefined4 *)(lVar3 + 0x2c);
  }
  if (iVar4 == 2) {
    iStack_b8 = 2;
  }
  else {
    iStack_b8 = iRam000000018085cdd0;
    uStack_b4 = uRam000000018085cdd4;
    uStack_b0 = uRam000000018085cdd8;
    uStack_ac = uRam000000018085cddc;
  }
  if ((iStack_b8 == 0) ||
     (lVar3 = CONCAT44(uStack_ac,uStack_b0), *(char *)(CONCAT44(uStack_ac,uStack_b0) + 0x44) != '\0'
     )) {
    lVar3 = 0;
  }
  if (0xf < uStack_68) {
    func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
  }
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  if (lVar3 == 0) {
    auStack_c8[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_60,3,&UNK_1807655f8,0x16ac);
    iStack_b8 = 1;
    uVar2 = FUN_1806e5700(uVar2,&UNK_180767370);
    func_0x0001806e5630(auStack_c8,uVar2);
    FUN_1806e55d0(auStack_60);
  }
  plVar1 = (longlong *)(**(code **)(*param_3 + 0xa8))(param_3);
  plVar1 = (longlong *)(**(code **)(*plVar1 + 0x250))(plVar1,param_3,lVar3,0);
  (**(code **)(*plVar1 + 0x80))(plVar1,param_2);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_e8);
  return;
}

