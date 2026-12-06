
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d77e0(undefined8 *param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  char cVar4;
  longlong *plVar5;
  undefined8 uVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  uint uVar10;
  bool bVar11;
  undefined1 auStack_138 [32];
  undefined8 uStack_118;
  undefined1 auStack_108 [16];
  uint uStack_f8;
  undefined4 uStack_f4;
  undefined4 uStack_f0;
  undefined4 uStack_ec;
  longlong lStack_e8;
  undefined8 uStack_e0;
  char cStack_d8;
  undefined7 uStack_d7;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  longlong lStack_b8;
  char *pcStack_b0;
  ulonglong uStack_a0;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  ulonglong uStack_48;
  
  uStack_e0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  uVar9 = 0;
  uStack_f8 = 0;
  plVar1 = *(longlong **)(param_2 + 0x48);
  plVar2 = *(longlong **)(param_2 + 0x40);
  param_1[1] = param_2;
  uStack_c0 = 0xf;
  uStack_c8 = 0;
  cStack_d8 = '\0';
  lStack_e8 = param_2;
  FUN_180577de0(&cStack_d8,&UNK_180766ec0,0x14);
  plVar5 = (longlong *)(**(code **)(*plVar1 + 0xb0))(plVar1,&uStack_80);
  lStack_b8 = *plVar5;
  plVar5 = *(longlong **)(*(longlong *)(lStack_b8 + 0x10) + 0x98);
  pcStack_b0 = &cStack_d8;
  if (0xf < uStack_c0) {
    pcStack_b0 = (char *)CONCAT71(uStack_d7,cStack_d8);
  }
  FUN_1806e3a00(plVar5,&uStack_f8,&lStack_b8);
  lVar3 = CONCAT44(uStack_f4,uStack_f8);
  uVar10 = uRam000000018085cdd0;
  uStack_f4 = uRam000000018085cdd4;
  uStack_f0 = uRam000000018085cdd8;
  uStack_ec = uRam000000018085cddc;
  if ((lVar3 != *plVar5) && ((uint *)(lVar3 + 0x20) != (uint *)0x0)) {
    uVar10 = *(uint *)(lVar3 + 0x20);
    uStack_f4 = *(undefined4 *)(lVar3 + 0x24);
    uStack_f0 = *(undefined4 *)(lVar3 + 0x28);
    uStack_ec = *(undefined4 *)(lVar3 + 0x2c);
  }
  if (uVar10 == 2) {
    uStack_f8 = 2;
  }
  else {
    uStack_f8 = uRam000000018085cdd0;
    uStack_f4 = uRam000000018085cdd4;
    uStack_f0 = uRam000000018085cdd8;
    uStack_ec = uRam000000018085cddc;
  }
  if ((uStack_f8 == 0) ||
     (uVar8 = CONCAT44(uStack_ec,uStack_f0), *(char *)(CONCAT44(uStack_ec,uStack_f0) + 0x44) != '\0'
     )) {
    uVar8 = uVar9;
  }
  if (0xf < uStack_c0) {
    func_0x000180745cac(CONCAT71(uStack_d7,cStack_d8));
  }
  uStack_c0 = 0xf;
  uStack_c8 = 0;
  cStack_d8 = '\0';
  bVar11 = uVar8 == 0;
  if (bVar11) {
    auStack_108[0] = 0;
    uVar6 = func_0x0001806e5510(&lStack_b8,3,&UNK_1807655f8,0x15b4);
    uStack_f8 = 1;
    uVar6 = FUN_1806e5700(uVar6,&UNK_180766ed8);
    uVar6 = FUN_1806e5700(uVar6,&UNK_180766f10);
    func_0x0001806e5630(auStack_108,uVar6);
  }
  uVar10 = (uint)bVar11;
  if (bVar11) {
    uVar10 = 0;
    FUN_1806e55d0(&lStack_b8);
  }
  plVar5 = (longlong *)(**(code **)(*plVar1 + 0xa8))(plVar1);
  (**(code **)(*plVar5 + 0x30))(plVar5,plVar1,uVar8);
  uStack_c0 = 0xf;
  uStack_c8 = 0;
  cStack_d8 = '\0';
  FUN_180577de0(&cStack_d8,&UNK_180766ec0,0x14);
  plVar5 = (longlong *)(**(code **)(*plVar2 + 0xb0))(plVar2,&uStack_80);
  lStack_b8 = *plVar5;
  plVar5 = *(longlong **)(*(longlong *)(lStack_b8 + 0x10) + 0x98);
  pcStack_b0 = &cStack_d8;
  if (0xf < uStack_c0) {
    pcStack_b0 = (char *)CONCAT71(uStack_d7,cStack_d8);
  }
  FUN_1806e3a00(plVar5,&uStack_f8,&lStack_b8);
  lVar3 = CONCAT44(uStack_f4,uStack_f8);
  uVar7 = uRam000000018085cdd0;
  uStack_f4 = uRam000000018085cdd4;
  uStack_f0 = uRam000000018085cdd8;
  uStack_ec = uRam000000018085cddc;
  if ((lVar3 != *plVar5) && ((uint *)(lVar3 + 0x20) != (uint *)0x0)) {
    uVar7 = *(uint *)(lVar3 + 0x20);
    uStack_f4 = *(undefined4 *)(lVar3 + 0x24);
    uStack_f0 = *(undefined4 *)(lVar3 + 0x28);
    uStack_ec = *(undefined4 *)(lVar3 + 0x2c);
  }
  if (uVar7 == 2) {
    uStack_f8 = 2;
  }
  else {
    uStack_f8 = uRam000000018085cdd0;
    uStack_f4 = uRam000000018085cdd4;
    uStack_f0 = uRam000000018085cdd8;
    uStack_ec = uRam000000018085cddc;
  }
  if ((uStack_f8 == 0) ||
     (uVar8 = CONCAT44(uStack_ec,uStack_f0), *(char *)(CONCAT44(uStack_ec,uStack_f0) + 0x44) != '\0'
     )) {
    uVar8 = uVar9;
  }
  if (0xf < uStack_c0) {
    func_0x000180745cac(CONCAT71(uStack_d7,cStack_d8));
  }
  uStack_c0 = 0xf;
  uStack_c8 = 0;
  cStack_d8 = '\0';
  if (uVar8 == 0) {
    auStack_108[0] = 0;
    uVar6 = func_0x0001806e5510(&lStack_b8,3,&UNK_1807655f8,0x15bc);
    uVar10 = uVar10 | 2;
    uStack_f8 = uVar10;
    uVar6 = FUN_1806e5700(uVar6,&UNK_180766f50);
    uVar6 = FUN_1806e5700(uVar6,&UNK_180766f10);
    func_0x0001806e5630(auStack_108,uVar6);
  }
  if ((uVar10 & 2) != 0) {
    uVar10 = uVar10 & 0xfffffffd;
    FUN_1806e55d0(&lStack_b8);
  }
  plVar5 = (longlong *)(**(code **)(*plVar2 + 0xa8))(plVar2);
  uStack_f8 = (**(code **)(*plVar5 + 0x28))(plVar5,plVar2,uVar8);
  if (0 < (int)uStack_f8) {
    do {
      plVar5 = (longlong *)(**(code **)(*plVar2 + 0xa8))(plVar2);
      uVar6 = (**(code **)(*plVar5 + 0x198))(plVar5,plVar2,uVar8,uVar9);
      param_1[2] = uVar6;
      cVar4 = FUN_1806d7d10(param_1,plVar1);
      if (cVar4 == '\0') {
        uVar9 = 1;
        goto code_r0x0001806d7b43;
      }
      uVar7 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar7;
    } while ((int)uVar7 < (int)uStack_f8);
    uVar9 = 0;
  }
code_r0x0001806d7b43:
  param_1[2] = 0;
  param_1[1] = 0;
  if ((char)uVar9 == '\0') {
    uStack_c0 = 0xf;
    uStack_c8 = 0;
    cStack_d8 = (char)uVar9;
    cVar4 = FUN_1806f57b0(plVar1,&cStack_d8);
    if (cVar4 == '\0') {
      auStack_108[0] = 0;
      uVar6 = func_0x0001806e5510(&uStack_80,3,&UNK_1807655f8,0x15d9);
      uVar10 = uVar10 | 4;
      uStack_f8 = uVar10;
      uVar6 = FUN_1806e5700(uVar6,&UNK_180766f90);
      uVar6 = FUN_1806e5700(uVar6,&UNK_180766fc8);
      func_0x0001806e5630(auStack_108,uVar6);
    }
    if ((uVar10 & 4) != 0) {
      uVar10 = uVar10 & 0xfffffffb;
      FUN_1806e55d0(&uStack_80);
    }
    cVar4 = func_0x0001806f60d0(plVar1,&cStack_d8);
    if (cVar4 == '\0') {
      auStack_108[0] = 0;
      uVar6 = func_0x0001806e5510(&uStack_80,3,&UNK_1807655f8,0x15db);
      uVar10 = uVar10 | 8;
      uStack_f8 = uVar10;
      uVar6 = FUN_1806e5700(uVar6,&UNK_180766ff8);
      uVar6 = FUN_1806e5700(uVar6,&UNK_180767030);
      func_0x0001806e5630(auStack_108,uVar6);
    }
    if ((uVar10 & 8) != 0) {
      FUN_1806e55d0(&uStack_80);
    }
    cVar4 = (**(code **)(*plVar1 + 0x38))(plVar1);
    if (cVar4 == '\0') {
      uVar6 = (**(code **)(*plVar1 + 0x40))(plVar1,&lStack_b8);
      uStack_118 = FUN_180596dd0(&uStack_80,&UNK_180767070,uVar6);
      FUN_1806c9d60(*param_1,lStack_e8 + 0x20,plVar2,9);
      if (0xf < uStack_68) {
        func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
      }
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
      if (0xf < uStack_a0) {
        func_0x000180745cac(lStack_b8);
      }
    }
    if (0xf < uStack_c0) {
      func_0x000180745cac(CONCAT71(uStack_d7,cStack_d8));
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_138);
  return;
}

