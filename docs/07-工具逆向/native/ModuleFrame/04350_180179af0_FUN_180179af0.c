
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180179af0(longlong *param_1,longlong param_2)

{
  char cVar1;
  longlong lVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  ldiv_t lVar10;
  char *pcVar11;
  undefined8 *puVar12;
  ldiv_t lVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 **ppuVar16;
  longlong *plVar17;
  ulonglong uVar18;
  int iVar19;
  ldiv_t lVar20;
  char *pcVar21;
  uint uVar22;
  size_t sVar23;
  int iVar24;
  ulonglong uVar25;
  ulonglong uVar26;
  undefined4 uVar27;
  undefined1 auStack_178 [32];
  char *local_158;
  int local_148 [2];
  undefined8 *local_140;
  longlong *local_138;
  longlong local_130;
  longlong *local_128;
  longlong local_120;
  ldiv_t local_118;
  undefined8 *local_110;
  undefined8 local_108;
  undefined8 *local_100;
  undefined8 local_f8;
  longlong local_f0;
  undefined8 *local_e8;
  undefined8 *local_e0;
  undefined8 *local_d8;
  longlong local_d0;
  longlong local_c8;
  undefined8 *local_c0;
  undefined8 local_b8;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90 [5];
  undefined1 local_68;
  undefined7 uStack_67;
  char local_60;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_b8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  iVar24 = 0;
  uVar22 = 0;
  local_148[0] = 0;
  local_130 = param_2;
  local_128 = param_1;
  FUN_180176350(param_1[1]);
  puVar6 = (undefined8 *)FUN_180177d50(param_1[1],0xa8);
  param_1[0xb] = (longlong)puVar6;
  *(undefined1 *)(puVar6 + 0x10) = 0;
  local_140 = puVar6;
  if ((*(uint *)(param_2 + 0x10) >> 10 & 1) == 0) {
    uVar7 = FUN_1801c6ff0();
    puVar6[0x14] = uVar7;
  }
  else {
    uVar7 = FUN_18016f020(param_1[1],0);
    lVar8 = *(longlong *)(param_2 + 200);
    if (lVar8 == 0) {
      lVar8 = *(longlong *)(DAT_1802b1708 + 200);
    }
    FUN_1801b9470(uVar7,lVar8);
    puVar6[0x14] = uVar7;
  }
  lVar8 = FUN_180177e20(param_1[1]);
  param_1[0xc] = lVar8;
  *(longlong *)(param_1[0xb] + 0x98) = lVar8;
  if ((*(byte *)(param_2 + 0x10) & 1) == 0) {
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    FUN_180006300(&local_68,&DAT_18021cf35,0);
    local_90[0] = 0xf;
    local_98 = 0;
    local_a8 = 0;
    FUN_180006300(&local_a8,"Missing field: FileDescriptorProto.name.",0x28);
    local_158 = &local_a8;
    FUN_180176450(param_1,&local_68,param_2,9);
    if (0xf < local_90[0]) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    if (0xf < local_50) {
      operator_delete((void *)CONCAT71(uStack_67,local_68));
    }
  }
  puVar6 = *(undefined8 **)(param_2 + 0xd0);
  if (puVar6[2] == 0) {
LAB_180179d87:
    *(undefined4 *)(param_1[0xb] + 0x7c) = 2;
  }
  else {
    uVar18 = puVar6[2];
    puVar14 = puVar6;
    if (0xf < (ulonglong)puVar6[3]) {
      puVar14 = (undefined8 *)*puVar6;
    }
    sVar23 = 6;
    if (uVar18 < 6) {
      sVar23 = uVar18;
    }
    if (sVar23 != 0) {
      uVar22 = memcmp(puVar14,"proto2",sVar23);
    }
    if (uVar22 == 0) {
      if (uVar18 < 6) {
        uVar22 = 0xffffffff;
      }
      else {
        uVar22 = (uint)(uVar18 != 6);
      }
    }
    if (uVar22 == 0) goto LAB_180179d87;
    if (0xf < (ulonglong)puVar6[3]) {
      puVar6 = (undefined8 *)*puVar6;
    }
    sVar23 = 6;
    if (uVar18 < 6) {
      sVar23 = uVar18;
    }
    if (sVar23 == 0) {
      uVar22 = 0;
    }
    else {
      uVar22 = memcmp(puVar6,"proto3",sVar23);
    }
    if (uVar22 == 0) {
      if (uVar18 < 6) {
        uVar22 = 0xffffffff;
      }
      else {
        uVar22 = (uint)(uVar18 != 6);
      }
    }
    if (uVar22 == 0) {
      *(undefined4 *)(param_1[0xb] + 0x7c) = 3;
    }
    else {
      *(undefined4 *)(param_1[0xb] + 0x7c) = 0;
      local_158 = (char *)FUN_18016e4c0(&local_a8,"Unrecognized syntax: ",
                                        *(undefined8 *)(param_2 + 0xd0));
      FUN_180176450(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
      if (0xf < local_90[0]) {
        operator_delete((void *)CONCAT71(uStack_a7,local_a8));
      }
    }
  }
  uVar7 = FUN_180177f80(param_1[1],*(undefined8 *)(param_2 + 0x18));
  puVar6 = local_140;
  *local_140 = uVar7;
  if ((*(uint *)(param_2 + 0x10) >> 1 & 1) == 0) {
    local_90[0] = 0xf;
    local_98 = 0;
    local_a8 = 0;
    FUN_180006300(&local_a8,&DAT_18021cf35,0);
    uVar7 = FUN_180177f80(param_1[1],&local_a8);
    puVar6[1] = uVar7;
    if (0xf < local_90[0]) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
  }
  else {
    uVar7 = FUN_180177f80(param_1[1],*(undefined8 *)(param_2 + 0x20));
    puVar6[1] = uVar7;
  }
  puVar6[2] = *param_1;
  cVar5 = FUN_180176820(param_1[1],puVar6);
  if (cVar5 == '\0') {
    local_158 = "A file with this name is already in the pool.";
    FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
    FUN_1801881f0(param_1[1]);
    return (undefined8 *)0x0;
  }
  if (*(longlong *)(puVar6[1] + 0x10) != 0) {
    FUN_180176eb0(param_1,puVar6[1],param_2,puVar6);
  }
  local_100 = (undefined8 *)0x0;
  local_f8 = 0;
  local_100 = (undefined8 *)FUN_180020380(&local_100);
  *(undefined4 *)(puVar6 + 3) = *(undefined4 *)(param_2 + 0x30);
  uVar7 = FUN_180177d50(param_1[1],*(int *)(param_2 + 0x30) * 8);
  puVar6[4] = uVar7;
  local_138 = param_1 + 0xf;
  FUN_180190140(local_138);
  local_110 = (undefined8 *)0x0;
  local_108 = 0;
  local_110 = (undefined8 *)FUN_180079120(&local_110);
  local_f0 = 8;
  if (0 < *(int *)(param_2 + 0x50)) {
    lVar8 = 8;
    do {
      local_148[0] = *(int *)(lVar8 + *(longlong *)(param_2 + 0x58));
      local_158 = (char *)CONCAT71(local_158._1_7_,DAT_1802b1584);
      FUN_180071bb0(&local_110,&local_68,0,local_148);
      iVar24 = iVar24 + 1;
      lVar8 = lVar8 + 4;
      puVar6 = local_140;
    } while (iVar24 < *(int *)(param_2 + 0x50));
  }
  local_148[0] = 0;
  if (0 < *(int *)(param_2 + 0x30)) {
    local_120 = 0;
LAB_180179f60:
    lVar8 = local_120;
    iVar24 = local_148[0];
    lVar13.quot = 0;
    lVar13.rem = 0;
    local_158 = (char *)CONCAT71(local_158._1_7_,DAT_1802b1584);
    FUN_1800203d0(&local_100,&local_68,0,
                  *(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + local_120));
    if (local_60 == '\0') {
      FUN_180177980(param_1,param_2,iVar24);
    }
    pcVar21 = *(char **)(*(longlong *)(param_2 + 0x38) + 8 + lVar8);
    lVar8 = param_1[1];
    if (0xf < *(ulonglong *)(pcVar21 + 0x18)) {
      pcVar21 = *(char **)pcVar21;
    }
    uVar18 = 0xcbf29ce484222325;
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (pcVar21[lVar9] != '\0');
    lVar20 = lVar13;
    if (lVar9 != 0) {
      do {
        uVar18 = (uVar18 ^ (byte)pcVar21[(longlong)lVar20]) * 0x100000001b3;
        lVar20 = (ldiv_t)((longlong)lVar20 + 1);
        lVar10.quot = -1;
        lVar10.rem = -1;
        do {
          lVar10 = (ldiv_t)((longlong)lVar10 + 1);
        } while (pcVar21[(longlong)lVar10] != '\0');
      } while ((ulonglong)lVar20 < (ulonglong)lVar10);
    }
    local_118 = ldiv(((uint)uVar18 ^ (uint)(uVar18 >> 0x20)) & 0x7fffffff,0x1f31d);
    lVar3 = local_120;
    lVar9 = local_130;
    iVar19 = local_118.rem * 0x41a7 + local_118.quot * -0xb14;
    if (iVar19 < 0) {
      iVar19 = iVar19 + 0x7fffffff;
    }
    uVar18 = (longlong)iVar19 & *(ulonglong *)(lVar8 + 0x1a0);
    if (*(ulonglong *)(lVar8 + 0x1a8) <= uVar18) {
      uVar18 = uVar18 + (-1 - (*(ulonglong *)(lVar8 + 0x1a0) >> 1));
    }
    lVar2 = *(longlong *)(lVar8 + 0x188);
    puVar6 = *(undefined8 **)(lVar2 + uVar18 * 0x10);
    puVar14 = *(undefined8 **)(lVar8 + 0x178);
    do {
      puVar15 = puVar14;
      if (*(undefined8 **)(lVar2 + uVar18 * 0x10) != puVar14) {
        puVar15 = (undefined8 *)**(undefined8 **)(lVar2 + uVar18 * 0x10 + 8);
      }
      puVar12 = puVar14;
      if (puVar6 == puVar15) goto LAB_18017a0f4;
      pcVar11 = (char *)puVar6[2];
      lVar8 = (longlong)pcVar21 - (longlong)pcVar11;
      do {
        cVar5 = *pcVar11;
        cVar1 = pcVar11[lVar8];
        if (cVar5 != cVar1) break;
        pcVar11 = pcVar11 + 1;
      } while (cVar1 != '\0');
      if (cVar5 == cVar1) goto LAB_18017a0b1;
      puVar6 = (undefined8 *)*puVar6;
    } while( true );
  }
LAB_18017a2e4:
  uVar18 = 0;
  uVar27 = 0;
  uVar7 = FUN_180177d50(param_1[1],*(int *)(param_2 + 0x40) * 4);
  puVar6[6] = uVar7;
  if (0 < *(int *)(param_2 + 0x40)) {
    lVar8 = 8;
    uVar26 = uVar18;
    uVar25 = uVar18;
    do {
      iVar24 = *(int *)(lVar8 + *(longlong *)(param_2 + 0x48));
      if ((iVar24 < 0) || (*(int *)(param_2 + 0x30) <= iVar24)) {
        uVar7 = *(undefined8 *)(param_2 + 0x18);
        local_90[0] = 0xf;
        local_98 = 0;
        local_a8 = 0;
        FUN_180006300(&local_a8,"Invalid public dependency index.",0x20);
        local_158 = &local_a8;
        FUN_180176450(param_1,uVar7,param_2,9);
        puVar6 = local_140;
        if (0xf < local_90[0]) {
          operator_delete((void *)CONCAT71(uStack_a7,local_a8));
          puVar6 = local_140;
        }
      }
      else {
        *(int *)(uVar26 + puVar6[6]) = iVar24;
        uVar25 = (ulonglong)((int)uVar25 + 1);
        uVar26 = uVar26 + 4;
        local_138 = *(longlong **)(puVar6[4] + (longlong)iVar24 * 8);
        FUN_180191a40(param_1 + 0xf,&local_138);
      }
      uVar27 = (undefined4)uVar25;
      uVar22 = (int)uVar18 + 1;
      uVar18 = (ulonglong)uVar22;
      lVar8 = lVar8 + 4;
    } while ((int)uVar22 < *(int *)(param_2 + 0x40));
  }
  puVar6 = local_140;
  uVar18 = 0;
  *(undefined4 *)(local_140 + 5) = uVar27;
  cVar5 = *(char *)((longlong)*(longlong **)(param_1[0xd] + 8) + 0x19);
  plVar17 = *(longlong **)(param_1[0xd] + 8);
  plVar4 = local_128;
  while (local_128 = plVar4, cVar5 == '\0') {
    FUN_18018d520(param_1 + 0xd,plVar17[2]);
    plVar4 = (longlong *)*plVar17;
    operator_delete(plVar17);
    cVar5 = *(char *)((longlong)plVar4 + 0x19);
    plVar17 = plVar4;
    plVar4 = local_128;
  }
  *(longlong *)(param_1[0xd] + 8) = param_1[0xd];
  *(longlong *)param_1[0xd] = param_1[0xd];
  *(longlong *)(param_1[0xd] + 0x10) = param_1[0xd];
  param_1[0xe] = 0;
  uVar26 = uVar18;
  if (0 < *(int *)(puVar6 + 3)) {
    do {
      plVar17 = *(longlong **)(uVar18 + puVar6[4]);
      local_138 = plVar17;
      if (plVar17 != (longlong *)0x0) {
        local_158 = (char *)CONCAT71(local_158._1_7_,DAT_1802b1584);
        FUN_180173fc0(param_1 + 0xd,&local_68,0,&local_138);
        if (local_60 != '\0') {
          lVar8 = 0;
          for (iVar24 = 0; puVar6 = local_140, iVar24 < (int)plVar17[5]; iVar24 = iVar24 + 1) {
            FUN_180187c40(plVar4,*(undefined8 *)
                                  (plVar17[4] + (longlong)*(int *)(plVar17[6] + lVar8) * 8));
            lVar8 = lVar8 + 4;
          }
        }
      }
      uVar22 = (int)uVar26 + 1;
      uVar18 = uVar18 + 8;
      param_2 = local_130;
      uVar26 = (ulonglong)uVar22;
    } while ((int)uVar22 < *(int *)(puVar6 + 3));
  }
  plVar17 = local_128;
  iVar24 = 0;
  iVar19 = 0;
  uVar7 = FUN_180177d50(local_128[1],*(int *)(param_2 + 0x50) * 4);
  puVar14 = local_140;
  puVar6[8] = uVar7;
  uVar26 = 0;
  uVar18 = uVar26;
  if (0 < *(int *)(param_2 + 0x50)) {
    do {
      iVar19 = *(int *)(local_f0 + *(longlong *)(param_2 + 0x58));
      if ((iVar19 < 0) || (*(int *)(param_2 + 0x30) <= iVar19)) {
        uVar7 = *(undefined8 *)(param_2 + 0x18);
        local_90[0] = 0xf;
        local_98 = 0;
        local_a8 = 0;
        FUN_180006300(&local_a8,"Invalid weak dependency index.",0x1e);
        local_158 = &local_a8;
        FUN_180176450(plVar17,uVar7,param_2,9);
        iVar19 = iVar24;
        if (0xf < local_90[0]) {
          operator_delete((void *)CONCAT71(uStack_a7,local_a8));
        }
      }
      else {
        *(int *)(uVar26 + puVar14[8]) = iVar19;
        uVar26 = uVar26 + 4;
        iVar19 = iVar24 + 1;
      }
      uVar22 = (int)uVar18 + 1;
      local_f0 = local_f0 + 4;
      puVar6 = local_140;
      uVar18 = (ulonglong)uVar22;
      iVar24 = iVar19;
    } while ((int)uVar22 < *(int *)(param_2 + 0x50));
  }
  puVar12 = (undefined8 *)0x0;
  *(int *)(puVar6 + 7) = iVar19;
  *(undefined4 *)(puVar6 + 9) = *(undefined4 *)(param_2 + 0x68);
  uVar7 = FUN_180177d50(plVar17[1],*(int *)(param_2 + 0x68) * 0xa8);
  puVar6[10] = uVar7;
  puVar14 = puVar12;
  puVar15 = puVar12;
  if (0 < *(int *)(param_2 + 0x68)) {
    do {
      FUN_18017aa20(plVar17,*(undefined8 *)((longlong)puVar15 + *(longlong *)(param_2 + 0x70) + 8),0
                    ,(longlong)(int)puVar14 * 0xa8 + puVar6[10]);
      uVar22 = (int)puVar14 + 1;
      puVar14 = (undefined8 *)(ulonglong)uVar22;
      puVar15 = puVar15 + 1;
    } while ((int)uVar22 < *(int *)(param_2 + 0x68));
  }
  *(undefined4 *)(puVar6 + 0xb) = *(undefined4 *)(param_2 + 0x80);
  uVar7 = FUN_180177d50(plVar17[1],*(int *)(param_2 + 0x80) * 0x38);
  puVar6[0xc] = uVar7;
  puVar14 = puVar12;
  puVar15 = puVar12;
  if (0 < *(int *)(param_2 + 0x80)) {
    do {
      FUN_180178140(plVar17,*(undefined8 *)((longlong)puVar15 + *(longlong *)(param_2 + 0x88) + 8),0
                    ,(longlong)(int)puVar14 * 0x38 + puVar6[0xc]);
      uVar22 = (int)puVar14 + 1;
      puVar14 = (undefined8 *)(ulonglong)uVar22;
      puVar15 = puVar15 + 1;
    } while ((int)uVar22 < *(int *)(param_2 + 0x80));
  }
  *(undefined4 *)(puVar6 + 0xd) = *(undefined4 *)(param_2 + 0x98);
  uVar7 = FUN_180177d50(plVar17[1],*(int *)(param_2 + 0x98) * 0x30);
  puVar6[0xe] = uVar7;
  puVar14 = puVar12;
  puVar15 = puVar12;
  if (0 < *(int *)(param_2 + 0x98)) {
    do {
      FUN_18017c3e0(plVar17,*(undefined8 *)((longlong)puVar15 + *(longlong *)(param_2 + 0xa0) + 8),0
                    ,(longlong)(int)puVar14 * 0x30 + puVar6[0xe]);
      uVar22 = (int)puVar14 + 1;
      puVar14 = (undefined8 *)(ulonglong)uVar22;
      puVar15 = puVar15 + 1;
    } while ((int)uVar22 < *(int *)(param_2 + 0x98));
  }
  *(undefined4 *)(puVar6 + 0xf) = *(undefined4 *)(param_2 + 0xb0);
  uVar7 = FUN_180177d50(plVar17[1],*(int *)(param_2 + 0xb0) * 0x90);
  puVar6[0x11] = uVar7;
  puVar14 = puVar12;
  puVar15 = puVar12;
  if (0 < *(int *)(param_2 + 0xb0)) {
    do {
      local_158 = (char *)CONCAT71(local_158._1_7_,1);
      FUN_180178770(plVar17,*(undefined8 *)((longlong)puVar15 + *(longlong *)(param_2 + 0xb8) + 8),0
                    ,(longlong)(int)puVar14 * 0x90 + puVar6[0x11]);
      uVar22 = (int)puVar14 + 1;
      puVar14 = (undefined8 *)(ulonglong)uVar22;
      puVar15 = puVar15 + 1;
    } while ((int)uVar22 < *(int *)(param_2 + 0xb0));
  }
  if ((*(uint *)(param_2 + 0x10) >> 9 & 1) == 0) {
    puVar6[0x12] = 0;
  }
  else {
    lVar8 = *(longlong *)(param_2 + 0xc0);
    if (lVar8 == 0) {
      lVar8 = *(longlong *)(DAT_1802b1708 + 0xc0);
    }
    FUN_180177f00(plVar17,lVar8,puVar6);
  }
  FUN_18017e490(plVar17,puVar6,param_2);
  if ((char)plVar17[6] == '\0') {
    FUN_180175110(&local_a8,plVar17);
    lVar8 = plVar17[3];
    if (lVar8 != plVar17[4]) {
      do {
        FUN_180185520(&local_a8,lVar8);
        lVar8 = lVar8 + 0x50;
      } while (lVar8 != plVar17[4]);
    }
    std::_Container_base0::_Orphan_all((_Container_base0 *)(plVar17 + 3));
    FUN_18018d1e0(plVar17 + 3,plVar17[3],plVar17[4]);
    plVar17[4] = plVar17[3];
    FUN_1801c9280(local_90);
    if (((char)plVar17[6] == '\0') &&
       (FUN_18018abb0(plVar17,puVar6,param_2), (char)plVar17[6] == '\0')) goto LAB_18017a84b;
  }
  puVar14 = puVar12;
  puVar15 = puVar12;
  if (0 < *(int *)(param_2 + 0x68)) {
    do {
      FUN_180182120(plVar17,(longlong)(int)puVar14 * 0xa8 + puVar6[10],
                    *(undefined8 *)((longlong)puVar15 + *(longlong *)(param_2 + 0x70) + 8));
      uVar22 = (int)puVar14 + 1;
      puVar14 = (undefined8 *)(ulonglong)uVar22;
      puVar15 = puVar15 + 1;
    } while ((int)uVar22 < *(int *)(param_2 + 0x68));
  }
LAB_18017a84b:
  if (plVar17[0x10] != 0) {
    FUN_180186a90(plVar17,param_2,puVar6);
  }
  if ((char)plVar17[6] == '\0') {
    lVar8 = plVar17[1];
    *(longlong *)(lVar8 + 0x1d0) = *(longlong *)(lVar8 + 0x1d0) + -0x1c;
    if (*(longlong *)(lVar8 + 0x1c8) == *(longlong *)(lVar8 + 0x1d0)) {
      std::_Container_base0::_Orphan_all((_Container_base0 *)(lVar8 + 0x1e0));
      *(undefined8 *)(lVar8 + 0x1e8) = *(undefined8 *)(lVar8 + 0x1e0);
      std::_Container_base0::_Orphan_all((_Container_base0 *)(lVar8 + 0x1f8));
      *(undefined8 *)(lVar8 + 0x200) = *(undefined8 *)(lVar8 + 0x1f8);
      std::_Container_base0::_Orphan_all((_Container_base0 *)(lVar8 + 0x210));
      *(undefined8 *)(lVar8 + 0x218) = *(undefined8 *)(lVar8 + 0x210);
    }
  }
  else {
    FUN_1801881f0(plVar17[1]);
    puVar6 = puVar12;
  }
  FUN_18006f0c0(&local_110,&local_138,*local_110,local_110);
  operator_delete(local_110);
  FUN_1800201d0(&local_100,&local_138,*local_100,local_100);
  operator_delete(local_100);
  return puVar6;
LAB_18017a0b1:
  lVar8 = puVar6[2] - (longlong)pcVar21;
  do {
    cVar5 = *pcVar21;
    cVar1 = pcVar21[lVar8];
    if (cVar5 != cVar1) break;
    pcVar21 = pcVar21 + 1;
  } while (cVar1 != '\0');
  if (cVar5 == cVar1) {
    local_e0 = puVar6;
    ppuVar16 = &local_e0;
  }
  else {
    local_c0 = puVar14;
    ppuVar16 = &local_c0;
  }
  puVar12 = *ppuVar16;
LAB_18017a0f4:
  if (((puVar12 == puVar14) ||
      (lVar13 = *(ldiv_t *)(puVar12 + 3), local_118 = lVar13, lVar13 == (ldiv_t)0x0)) &&
     ((*(longlong *)(*param_1 + 0x18) == 0 ||
      (lVar13 = (ldiv_t)FUN_180183970(*(longlong *)(*param_1 + 0x18),
                                      *(undefined8 *)
                                       (*(longlong *)(local_130 + 0x38) + 8 + local_120)),
      local_118 = lVar13, lVar13 == (ldiv_t)0x0)))) {
    if (*(char *)(*param_1 + 0x29) == '\0') {
      if (*(char *)(*param_1 + 0x2a) == '\0') {
        puVar14 = local_110;
        puVar6 = (undefined8 *)local_110[1];
        if (*(char *)((longlong)local_110[1] + 0x19) == '\0') {
          do {
            puVar15 = puVar6;
            if (*(int *)((longlong)puVar15 + 0x1c) < iVar24) {
              puVar6 = (undefined8 *)puVar15[2];
              puVar15 = puVar14;
            }
            else {
              puVar6 = (undefined8 *)*puVar15;
            }
            puVar14 = puVar15;
          } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
          if ((puVar15 == local_110) || (iVar24 < *(int *)((longlong)puVar15 + 0x1c)))
          goto LAB_18017a193;
          local_e8 = puVar15;
          ppuVar16 = &local_e8;
        }
        else {
LAB_18017a193:
          local_d8 = local_110;
          ppuVar16 = &local_d8;
        }
        if (*ppuVar16 != local_110) goto LAB_18017a1b3;
      }
      FUN_180176930(param_1,lVar9);
    }
    else {
LAB_18017a1b3:
      lVar13 = (ldiv_t)FUN_180187b10(param_1,*(undefined8 *)
                                              (*(longlong *)(lVar9 + 0x38) + 8 + lVar3));
    }
    goto LAB_18017a2ae;
  }
  lVar8 = *param_1;
  local_118 = lVar13;
  if (*(char *)(lVar8 + 0x28) == '\0') goto LAB_18017a2ae;
  lVar3 = *(longlong *)(lVar8 + 0x30);
  puVar6 = *(undefined8 **)(lVar9 + 0x18);
  lVar9 = FUN_1801b36d0(lVar8 + 0x30,puVar6);
  lVar8 = *(longlong *)(lVar8 + 0x30);
  if (lVar9 == lVar8) {
LAB_18017a266:
    local_c8 = lVar8;
    plVar17 = &local_c8;
  }
  else {
    puVar14 = (undefined8 *)(lVar9 + 0x20);
    uVar18 = *(ulonglong *)(lVar9 + 0x30);
    if (0xf < *(ulonglong *)(lVar9 + 0x38)) {
      puVar14 = (undefined8 *)*puVar14;
    }
    uVar26 = puVar6[2];
    if (0xf < (ulonglong)puVar6[3]) {
      puVar6 = (undefined8 *)*puVar6;
    }
    uVar25 = uVar18;
    if (uVar26 < uVar18) {
      uVar25 = uVar26;
    }
    if (uVar25 == 0) {
      uVar22 = 0;
    }
    else {
      uVar22 = memcmp(puVar6,puVar14,uVar25);
    }
    if (uVar22 == 0) {
      if (uVar26 < uVar18) {
        uVar22 = 0xffffffff;
      }
      else {
        uVar22 = (uint)(uVar26 != uVar18);
      }
    }
    if ((int)uVar22 < 0) goto LAB_18017a266;
    local_d0 = lVar9;
    plVar17 = &local_d0;
  }
  param_1 = local_128;
  iVar24 = local_148[0];
  if ((*plVar17 != lVar3) && (*(int *)((longlong)lVar13 + 0x28) == 0)) {
    local_158 = (char *)CONCAT71(local_158._1_7_,DAT_1802b1584);
    FUN_180173fc0(local_138,&local_a8,0,&local_118);
    param_1 = local_128;
    iVar24 = local_148[0];
  }
LAB_18017a2ae:
  *(ldiv_t *)(local_120 + local_140[4]) = lVar13;
  local_148[0] = iVar24 + 1;
  local_120 = local_120 + 8;
  puVar6 = local_140;
  param_2 = local_130;
  if (*(int *)(local_130 + 0x30) <= local_148[0]) goto LAB_18017a2e4;
  goto LAB_180179f60;
}

