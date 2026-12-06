
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18002ee90(longlong param_1)

{
  ulonglong uVar1;
  char cVar2;
  ushort uVar3;
  undefined ***pppuVar4;
  undefined8 *puVar5;
  undefined2 *puVar6;
  undefined2 *puVar7;
  undefined2 *puVar8;
  undefined1 *puVar9;
  undefined1 *puVar10;
  code *pcVar11;
  undefined1 auVar12 [16];
  double dVar13;
  double dVar14;
  ushort **ppuVar15;
  int iVar16;
  int iVar17;
  int *piVar18;
  undefined8 **ppuVar19;
  int *piVar20;
  ulonglong uVar21;
  ulonglong uVar22;
  ushort *puVar23;
  ushort *puVar24;
  char *pcVar25;
  longlong lVar26;
  ulonglong *puVar27;
  ulonglong *puVar28;
  undefined8 *puVar29;
  undefined8 *puVar30;
  undefined8 *puVar31;
  ushort **ppuVar32;
  undefined8 *puVar33;
  longlong lVar34;
  longlong lVar35;
  undefined2 uVar36;
  ulonglong uVar37;
  undefined2 uVar38;
  longlong *plVar39;
  ushort **ppuVar40;
  ushort *puVar41;
  ushort **ppuVar42;
  longlong *plVar43;
  bool bVar44;
  undefined8 uVar45;
  double dVar46;
  undefined1 auStack_838 [32];
  longlong local_818;
  undefined2 local_808;
  longlong local_800;
  ulonglong *local_7f8;
  ushort **local_7f0;
  longlong local_7e8;
  ushort *local_7e0;
  ushort *local_7d8;
  ushort **local_7c8;
  undefined8 *local_7c0;
  undefined8 *local_7b8;
  ulonglong local_7b0;
  undefined8 *local_7a8;
  undefined8 local_7a0;
  undefined8 *local_798;
  undefined8 local_790;
  longlong local_788;
  undefined **local_778;
  undefined2 local_770;
  void *local_768;
  undefined8 uStack_760;
  undefined8 local_758;
  undefined8 local_750;
  undefined8 local_748;
  void *local_740;
  undefined8 local_738;
  undefined8 uStack_730;
  undefined4 local_728;
  undefined4 local_724;
  undefined8 local_720;
  longlong *local_718;
  ulonglong local_710;
  longlong *local_708;
  ulonglong local_700;
  longlong local_6f8;
  void *local_6f0;
  undefined8 uStack_6e8;
  undefined8 local_6e0;
  void *pvStack_6d8;
  undefined8 local_6d0;
  undefined8 uStack_6c8;
  undefined1 local_6c0;
  undefined2 local_6be;
  undefined4 local_6bc;
  undefined8 *local_6b8;
  undefined8 *local_6b0;
  undefined8 *local_6a8;
  ulonglong local_6a0;
  undefined8 *local_698;
  undefined8 *local_690;
  undefined8 *local_688;
  undefined8 local_680;
  undefined8 local_678;
  undefined8 uStack_670;
  undefined8 local_668;
  undefined8 uStack_660;
  undefined8 local_658;
  undefined8 uStack_650;
  undefined **local_648;
  undefined2 local_640;
  undefined8 local_638;
  undefined8 uStack_630;
  undefined8 local_628;
  undefined8 local_620;
  undefined8 local_618;
  undefined8 local_610;
  undefined8 local_608;
  undefined8 uStack_600;
  undefined4 local_5f8;
  undefined8 local_5f0;
  undefined8 local_5e8;
  undefined8 uStack_5e0;
  undefined1 local_5d8 [1408];
  ulonglong local_58;
  
  local_680 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_838;
  uVar37 = (*(longlong *)(param_1 + 0x690) - *(longlong *)(param_1 + 0x688)) / 0x38;
  local_678 = 0;
  uStack_670 = 0;
  local_668 = 0;
  uStack_660 = 0;
  local_658 = 0;
  uStack_650 = 0;
  local_638 = 0;
  uStack_630 = 0;
  local_628 = 0;
  local_610 = 0;
  local_608 = 0;
  uStack_600 = 0;
  local_648 = YExcel::Worksheet::CellTable::RowBlock::DBCell::vftable;
  local_5f8 = 0;
  local_5f0 = 0;
  local_5e8 = 0;
  uStack_5e0 = 0;
  local_640 = 0xd7;
  local_620 = 4;
  local_618 = 8;
  local_7e8 = param_1;
  local_6a0 = uVar37;
  FUN_18002c460(local_5d8);
  local_768 = (void *)0x0;
  uStack_760 = 0;
  local_758 = 0;
  local_740 = (void *)0x0;
  local_738 = 0;
  uStack_730 = 0;
  local_778 = YExcel::Worksheet::CellTable::RowBlock::Row::vftable;
  local_728 = 0;
  local_724 = 0xff0000;
  local_720 = 0;
  local_770 = 0x208;
  local_750 = 0x10;
  local_748 = 0x14;
  local_6f0 = (void *)0x0;
  uStack_6e8 = 0;
  local_6e0 = 0;
  pvStack_6d8 = (void *)0x0;
  local_6d0 = 0;
  uStack_6c8 = 0;
  local_6c0 = 0xff;
  local_6be = 0;
  local_6bc = 0;
  local_798 = (undefined8 *)0x0;
  local_790 = 0;
  local_798 = (undefined8 *)FUN_180020380();
  local_7a8 = (undefined8 *)0x0;
  local_7a0 = 0;
  local_7a8 = (undefined8 *)FUN_180020380();
  plVar43 = (longlong *)(param_1 + 0x670);
  FUN_1800343d0(plVar43);
  uVar45 = FUN_1800342c0(plVar43,uVar37);
  *(undefined8 *)(param_1 + 0x560) = 0;
  local_708 = (longlong *)(param_1 + 0x568);
  FUN_180035690(uVar45,*(undefined8 *)(param_1 + 0x568),*(undefined8 *)(param_1 + 0x570));
  *(undefined8 *)(param_1 + 0x570) = *(undefined8 *)(param_1 + 0x568);
  dVar14 = DAT_18023a740;
  dVar13 = DAT_18023a720;
  local_710 = 0;
  if (uVar37 != 0) {
    do {
      lVar26 = local_710 * 0x38;
      local_700 = *(ulonglong *)(lVar26 + 0x10 + *(longlong *)(param_1 + 0x688));
      ppuVar40 = *(ushort ***)(lVar26 + 0x18 + *(longlong *)(param_1 + 0x688));
      lVar34 = local_710 * 0x220;
      *(undefined8 *)(lVar34 + 0xb8 + *plVar43) = 100000;
      *(ulonglong *)(lVar34 + 0xc0 + *plVar43) = local_700;
      *(undefined8 *)(lVar34 + 0x138 + *plVar43) = 100000;
      *(undefined2 *)(lVar34 + 0x148 + *plVar43) = 1000;
      *(ulonglong *)(lVar34 + 0x140 + *plVar43) = local_700;
      *(short *)(lVar34 + 0x14a + *plVar43) = (short)ppuVar40;
      if (local_710 != 0) {
        puVar24 = (ushort *)(lVar34 + 0x1b8 + *plVar43);
        *puVar24 = *puVar24 & 0xfdff;
      }
      plVar39 = (longlong *)(*plVar43 + 0x150 + lVar34);
      local_800 = lVar26;
      local_7c8 = ppuVar40;
      local_718 = plVar39;
      local_6f8 = lVar34;
      FUN_180034090(plVar39,(ulonglong)((local_700 & 0x1f) != 0) + (local_700 >> 5));
      local_7b0 = 0;
      local_788 = 0;
      if (local_700 != 0) {
        do {
          uVar37 = local_7b0;
          if ((local_7b0 & 0x1f) == 0) {
            local_7f8 = (ulonglong *)(*plVar39 + 0x18 + local_788 * 0xa0);
            local_788 = local_788 + 1;
          }
          puVar27 = local_7f8;
          local_808 = CONCAT11(local_808._1_1_,1);
          if ((ulonglong)((longlong)(local_7f8[2] - *local_7f8) / 0x578) < 1000) {
            FUN_180035da0(local_7f8,1000);
          }
          local_7f0 = (ushort **)0x0;
          if (ppuVar40 != (ushort **)0x0) {
            do {
              ppuVar40 = local_7f0;
              piVar18 = (int *)FUN_1800303a0(*(longlong *)(param_1 + 0x688) + lVar26,uVar37,
                                             local_7f0);
              lVar34 = local_6f8;
              iVar17 = *piVar18;
              if (iVar17 != 0) {
                plVar43 = (longlong *)(param_1 + 0x670);
                if (*(longlong *)(local_6f8 + 0xb8 + *plVar43) == 100000) {
                  *(ulonglong *)(local_6f8 + 0xb8 + *plVar43) = uVar37;
                  *(ulonglong *)(local_6f8 + 0x138 + *plVar43) = uVar37;
                  lVar26 = *plVar43;
                  iVar16 = (*(int *)(local_6f8 + 0xc0 + lVar26) -
                           *(int *)(local_6f8 + 0xb8 + lVar26)) + -1;
                  FUN_1800323a0(lVar26 + 0xd0 + local_6f8,
                                (longlong)(((int)(iVar16 + (iVar16 >> 0x1f & 0x1fU)) >> 5) + 1));
                }
                uVar38 = SUB82(ppuVar40,0);
                if (*(short *)(lVar34 + 0x148 + *(longlong *)(param_1 + 0x670)) == 1000) {
                  *(undefined2 *)(lVar34 + 0x148 + *(longlong *)(param_1 + 0x670)) = uVar38;
                }
                uVar36 = (undefined2)uVar37;
                if ((char)local_808 != '\0') {
                  puVar27 = (ulonglong *)(*local_718 + -0xa0 + local_788 * 0xa0);
                  pppuVar4 = (undefined ***)puVar27[1];
                  if ((&local_778 < pppuVar4) && ((undefined ***)*puVar27 <= &local_778)) {
                    lVar26 = (longlong)&local_778 - (longlong)*puVar27;
                    lVar26 = lVar26 / 6 + (lVar26 >> 0x3f);
                    if (pppuVar4 == (undefined ***)puVar27[2]) {
                      FUN_180035cd0(puVar27);
                    }
                    lVar26 = ((lVar26 >> 4) - (lVar26 >> 0x3f)) * 0x60 + *puVar27;
                    puVar5 = (undefined8 *)puVar27[1];
                    param_1 = local_7e8;
                    local_7c0 = puVar5;
                    local_7b8 = puVar5;
                    if (puVar5 != (undefined8 *)0x0) {
                      *puVar5 = YExcel::Record::vftable;
                      *(undefined2 *)(puVar5 + 1) = *(undefined2 *)(lVar26 + 8);
                      FUN_180030e60(puVar5 + 2,lVar26 + 0x10);
                      puVar5[5] = *(undefined8 *)(lVar26 + 0x28);
                      puVar5[6] = *(undefined8 *)(lVar26 + 0x30);
                      FUN_1800321e0(puVar5 + 7,lVar26 + 0x38);
                      *puVar5 = YExcel::Worksheet::CellTable::RowBlock::Row::vftable;
                      *(undefined2 *)(puVar5 + 10) = *(undefined2 *)(lVar26 + 0x50);
                      *(undefined2 *)((longlong)puVar5 + 0x52) = *(undefined2 *)(lVar26 + 0x52);
                      *(undefined2 *)((longlong)puVar5 + 0x54) = *(undefined2 *)(lVar26 + 0x54);
                      *(undefined2 *)((longlong)puVar5 + 0x56) = *(undefined2 *)(lVar26 + 0x56);
                      *(undefined2 *)(puVar5 + 0xb) = *(undefined2 *)(lVar26 + 0x58);
                      *(undefined2 *)((longlong)puVar5 + 0x5a) = *(undefined2 *)(lVar26 + 0x5a);
                      *(undefined4 *)((longlong)puVar5 + 0x5c) = *(undefined4 *)(lVar26 + 0x5c);
                      param_1 = local_7e8;
                    }
                  }
                  else {
                    if (pppuVar4 == (undefined ***)puVar27[2]) {
                      FUN_180035cd0(puVar27);
                    }
                    puVar5 = (undefined8 *)puVar27[1];
                    local_7c0 = puVar5;
                    local_7b8 = puVar5;
                    if (puVar5 != (undefined8 *)0x0) {
                      *puVar5 = YExcel::Record::vftable;
                      *(undefined2 *)(puVar5 + 1) = local_770;
                      FUN_180030e60(puVar5 + 2,&local_768);
                      puVar5[5] = local_750;
                      puVar5[6] = local_748;
                      FUN_1800321e0(puVar5 + 7,&local_740);
                      *puVar5 = YExcel::Worksheet::CellTable::RowBlock::Row::vftable;
                      *(undefined2 *)(puVar5 + 10) = (undefined2)local_728;
                      *(undefined2 *)((longlong)puVar5 + 0x52) = local_728._2_2_;
                      *(undefined2 *)((longlong)puVar5 + 0x54) = (undefined2)local_724;
                      *(undefined2 *)((longlong)puVar5 + 0x56) = local_724._2_2_;
                      *(undefined2 *)(puVar5 + 0xb) = (undefined2)local_720;
                      *(undefined2 *)((longlong)puVar5 + 0x5a) = local_720._2_2_;
                      *(undefined4 *)((longlong)puVar5 + 0x5c) = local_720._4_4_;
                    }
                  }
                  puVar27[1] = puVar27[1] + 0x60;
                  *(undefined2 *)(puVar27[1] - 0x10) = uVar36;
                  *(short *)(puVar27[1] - 0xc) = (short)local_7c8;
                  uVar22 = 0;
                  local_808 = 0;
                  puVar28 = puVar27 + 0x11;
                  puVar6 = (undefined2 *)puVar27[0x12];
                  if ((&local_808 < puVar6) &&
                     (puVar7 = (undefined2 *)*puVar28, puVar7 <= &local_808)) {
                    puVar8 = (undefined2 *)puVar27[0x13];
                    if ((puVar6 == puVar8) && ((longlong)puVar8 - (longlong)puVar6 >> 1 == 0)) {
                      lVar26 = (longlong)puVar6 - (longlong)puVar7 >> 1;
                      if (lVar26 == 0x7fffffffffffffff) {
                        std::_Xlength_error("vector<T> too long");
                        pcVar11 = (code *)swi(3);
                        (*pcVar11)();
                        return;
                      }
                      uVar1 = lVar26 + 1;
                      uVar21 = (longlong)puVar8 - (longlong)puVar7 >> 1;
                      if (uVar21 <= 0x7fffffffffffffff - (uVar21 >> 1)) {
                        uVar22 = uVar21 + (uVar21 >> 1);
                      }
                      if (uVar22 < uVar1) {
                        uVar22 = uVar1;
                      }
                      FUN_180036670(puVar28,uVar22);
                    }
                    if ((undefined2 *)puVar27[0x12] != (undefined2 *)0x0) {
                      *(undefined2 *)puVar27[0x12] =
                           *(undefined2 *)
                            (*puVar28 + ((longlong)&local_808 - (longlong)puVar7 >> 1) * 2);
                    }
                  }
                  else {
                    puVar7 = (undefined2 *)puVar27[0x13];
                    if ((puVar6 == puVar7) && ((longlong)puVar7 - (longlong)puVar6 >> 1 == 0)) {
                      lVar26 = (longlong)((longlong)puVar6 - *puVar28) >> 1;
                      if (lVar26 == 0x7fffffffffffffff) {
                        std::_Xlength_error("vector<T> too long");
                        pcVar11 = (code *)swi(3);
                        (*pcVar11)();
                        return;
                      }
                      uVar1 = lVar26 + 1;
                      uVar21 = (longlong)((longlong)puVar7 - *puVar28) >> 1;
                      if (uVar21 <= 0x7fffffffffffffff - (uVar21 >> 1)) {
                        uVar22 = uVar21 + (uVar21 >> 1);
                      }
                      if (uVar22 < uVar1) {
                        uVar22 = uVar1;
                      }
                      FUN_180036670(puVar28,uVar22);
                    }
                    if ((undefined2 *)puVar27[0x12] != (undefined2 *)0x0) {
                      *(undefined2 *)puVar27[0x12] = 0;
                    }
                  }
                  puVar27[0x12] = puVar27[0x12] + 2;
                  local_808 = (ushort)local_808._1_1_ << 8;
                  puVar27 = local_7f8;
                }
                puVar9 = (undefined1 *)puVar27[1];
                if ((local_5d8 < puVar9) && (puVar10 = (undefined1 *)*puVar27, puVar10 <= local_5d8)
                   ) {
                  if (puVar9 == (undefined1 *)puVar27[2]) {
                    FUN_180035eb0(puVar27);
                  }
                  local_7c0 = (undefined8 *)puVar27[1];
                  local_7b8 = local_7c0;
                  if (local_7c0 != (undefined8 *)0x0) {
                    FUN_180039010(local_7c0,
                                  ((longlong)(local_5d8 + -(longlong)puVar10) / 0x578) * 0x578 +
                                  *puVar27);
                  }
                }
                else {
                  if (puVar9 == (undefined1 *)puVar27[2]) {
                    FUN_180035eb0(puVar27);
                  }
                  local_7c0 = (undefined8 *)puVar27[1];
                  local_7b8 = local_7c0;
                  if (local_7c0 != (undefined8 *)0x0) {
                    FUN_180039010(local_7c0,local_5d8);
                  }
                }
                puVar27[1] = puVar27[1] + 0x578;
                uVar22 = (longlong)(puVar27[1] - *puVar27) / 0x578;
                auVar12._8_8_ = 0;
                auVar12._0_8_ = uVar22;
                lVar26 = SUB168(ZEXT816(0x624dd2f1a9fbe77) * auVar12,8);
                if ((uVar22 == ((uVar22 - lVar26 >> 1) + lVar26 >> 9) * 1000) &&
                   ((ulonglong)((longlong)(puVar27[2] - *puVar27) / 0x578) < uVar22 + 1000)) {
                  if (0x2ecfb9c8695362 < uVar22 + 1000) {
                    std::_Xlength_error("vector<T> too long");
                    pcVar11 = (code *)swi(3);
                    (*pcVar11)();
                    return;
                  }
                  FUN_180035da0(puVar27);
                }
                ppuVar15 = local_7c8;
                lVar34 = local_7e8;
                lVar26 = local_800;
                puVar5 = (undefined8 *)puVar27[1];
                local_7c0 = puVar5;
                ppuVar32 = ppuVar40;
                if (iVar17 == 1) {
                  while (ppuVar32 = (ushort **)((longlong)ppuVar32 + 1), ppuVar32 < ppuVar15) {
                    piVar20 = (int *)FUN_1800303a0(*(longlong *)(lVar34 + 0x688) + lVar26,uVar37,
                                                   ppuVar32);
                    if ((*piVar20 == 0) || (*piVar20 != *piVar18)) break;
                  }
                  *(undefined1 *)((longlong)local_7c0 - 0x576) = 1;
                  if ((ushort **)((longlong)ppuVar40 + 1) < ppuVar32) {
                    *(undefined2 *)(local_7c0 + -0xaf) = 0xbd;
                    *(undefined2 *)(local_7c0 + -0x73) = uVar36;
                    *(undefined2 *)((longlong)local_7c0 - 0x396) = uVar38;
                    *(short *)(local_7c0 + -0x6f) = (short)ppuVar32 + -1;
                    plVar43 = local_7c0 + -0x72;
                    FUN_180033ee0(plVar43,(longlong)ppuVar32 - (longlong)ppuVar40);
                    if (ppuVar32 <= ppuVar40) goto LAB_18002feff;
                    lVar35 = 0;
                    ppuVar15 = ppuVar40;
                    do {
                      ppuVar40 = ppuVar15;
                      piVar18 = (int *)FUN_1800303a0(local_800 + *(longlong *)(lVar34 + 0x688),
                                                     uVar37,ppuVar40);
                      if (*piVar18 == 1) {
                        iVar17 = piVar18[1];
                      }
                      else {
                        iVar17 = 0;
                        if (*piVar18 == 2) {
                          iVar17 = (int)*(double *)(piVar18 + 2);
                        }
                      }
                      *(uint *)(lVar35 + 4 + *plVar43) = iVar17 * 4 | 2;
                      lVar35 = lVar35 + 8;
                      lVar26 = local_800;
                      puVar27 = local_7f8;
                      ppuVar15 = (ushort **)((longlong)ppuVar40 + 1);
                    } while ((ushort **)((longlong)ppuVar40 + 1) < ppuVar32);
                  }
                  else {
                    *(undefined2 *)(local_7c0 + -0xaf) = 0x27e;
                    *(undefined2 *)(local_7c0 + -0x57) = uVar36;
                    *(undefined2 *)((longlong)local_7c0 - 0x2b6) = uVar38;
                    if (*piVar18 == 1) {
                      iVar17 = piVar18[1];
                    }
                    else if (*piVar18 == 2) {
                      iVar17 = (int)*(double *)(piVar18 + 2);
                    }
                    else {
                      iVar17 = 0;
                    }
                    *(uint *)(local_7c0 + -0x56) = iVar17 * 4 | 2;
                    lVar26 = local_800;
                    puVar27 = local_7f8;
                  }
                }
                else if (iVar17 == 2) {
                  if (*piVar18 == 2) {
                    dVar46 = *(double *)(piVar18 + 2);
                  }
                  else if (*piVar18 == 1) {
                    dVar46 = (double)piVar18[1];
                  }
                  else {
                    dVar46 = 0.0;
                  }
                  bVar44 = (int)(dVar46 * dVar13) * 100 == (int)(dVar46 * dVar14);
                  ppuVar32 = (ushort **)((longlong)ppuVar40 + 1);
                  ppuVar42 = ppuVar32;
                  if (ppuVar32 < local_7c8) {
                    while( true ) {
                      piVar20 = (int *)FUN_1800303a0(*(longlong *)(lVar34 + 0x688) + lVar26,uVar37,
                                                     ppuVar32);
                      iVar17 = *piVar20;
                      if ((iVar17 == 0) || (iVar17 != *piVar18)) break;
                      if (iVar17 == 2) {
                        dVar46 = *(double *)(piVar20 + 2);
                      }
                      else if (iVar17 == 1) {
                        dVar46 = (double)piVar20[1];
                      }
                      else {
                        dVar46 = 0.0;
                      }
                      if ((bVar44 != ((int)(dVar46 * dVar13) * 100 == (int)(dVar46 * dVar14))) ||
                         (ppuVar32 = (ushort **)((longlong)ppuVar32 + 1), ppuVar15 <= ppuVar32))
                      break;
                    }
                    ppuVar42 = (ushort **)((longlong)local_7f0 + 1);
                    ppuVar40 = local_7f0;
                  }
                  uVar38 = SUB82(ppuVar40,0);
                  if ((ppuVar42 < ppuVar32) && (bVar44)) {
                    *(undefined2 *)(local_7c0 + -0xaf) = 0xbd;
                    *(undefined1 *)((longlong)local_7c0 - 0x576) = 1;
                    *(undefined2 *)(local_7c0 + -0x73) = uVar36;
                    *(undefined2 *)((longlong)local_7c0 - 0x396) = uVar38;
                    *(short *)(local_7c0 + -0x6f) = (short)ppuVar32 + -1;
                    plVar43 = local_7c0 + -0x72;
                    FUN_180033ee0(plVar43,(longlong)ppuVar32 - (longlong)ppuVar40);
                    if (ppuVar40 < ppuVar32) {
                      lVar26 = 0;
                      do {
                        piVar18 = (int *)FUN_1800303a0(local_800 + *(longlong *)(local_7e8 + 0x688),
                                                       uVar37,ppuVar40);
                        if (*piVar18 == 2) {
                          local_7f0 = *(ushort ***)(piVar18 + 2);
                        }
                        else if (*piVar18 == 1) {
                          local_7f0 = (ushort **)(double)piVar18[1];
                        }
                        else {
                          local_7f0 = (ushort **)0x0;
                        }
                        bVar44 = (int)(double)local_7f0 * 100 != (int)((double)local_7f0 * dVar13);
                        if (bVar44) {
                          local_7f0 = (ushort **)((double)local_7f0 * dVar13);
                        }
                        *(uint *)(lVar26 + 4 + *plVar43) =
                             (int)((longlong)local_7f0 >> 0x22) * 4 | (uint)bVar44;
                        ppuVar40 = (ushort **)((longlong)ppuVar40 + 1);
                        lVar26 = lVar26 + 8;
                      } while (ppuVar40 < ppuVar32);
                    }
LAB_18002feff:
                    ppuVar40 = (ushort **)((longlong)ppuVar40 + -1);
                    lVar26 = local_800;
                    puVar27 = local_7f8;
                  }
                  else {
                    *(undefined1 *)((longlong)local_7c0 - 0x576) = 1;
                    puVar27 = local_7f8;
                    lVar26 = local_800;
                    if (bVar44) {
                      *(undefined2 *)(local_7c0 + -0xaf) = 0x27e;
                      *(undefined2 *)(local_7c0 + -0x57) = uVar36;
                      *(undefined2 *)((longlong)local_7c0 - 0x2b6) = uVar38;
                      if (*piVar18 == 2) {
                        dVar46 = *(double *)(piVar18 + 2);
                      }
                      else if (*piVar18 == 1) {
                        dVar46 = (double)piVar18[1];
                      }
                      else {
                        dVar46 = 0.0;
                      }
                      bVar44 = (int)dVar46 * 100 != (int)(dVar46 * dVar13);
                      if (bVar44) {
                        dVar46 = dVar46 * dVar13;
                      }
                      *(uint *)(local_7c0 + -0x56) =
                           (int)((longlong)dVar46 >> 0x22) * 4 | (uint)bVar44;
                    }
                    else {
                      *(undefined2 *)(local_7c0 + -0xaf) = 0x203;
                      *(undefined2 *)(local_7c0 + -100) = uVar36;
                      *(undefined2 *)((longlong)local_7c0 - 0x31e) = uVar38;
                      if (*piVar18 == 2) {
                        dVar46 = *(double *)(piVar18 + 2);
                      }
                      else if (*piVar18 == 1) {
                        dVar46 = (double)piVar18[1];
                      }
                      else {
                        dVar46 = 0.0;
                      }
                      local_7c0[-99] = dVar46;
                    }
                  }
                }
                else {
                  if (iVar17 == 3) {
                    *(undefined2 *)(puVar5 + -0xaf) = 0xfd;
                    *(undefined1 *)((longlong)puVar5 - 0x576) = 1;
                    *(undefined2 *)(puVar5 + -0x8e) = uVar36;
                    *(undefined2 *)((longlong)puVar5 - 0x46e) = uVar38;
                    if (*piVar18 == 3) {
                      lVar26 = *(longlong *)(piVar18 + 6) - *(longlong *)(piVar18 + 4);
                    }
                    else {
                      lVar26 = *(longlong *)(piVar18 + 0xc) - *(longlong *)(piVar18 + 10) >> 1;
                    }
                    FUN_180030de0(&local_7e0,lVar26);
                    if (*piVar18 == 3) {
                      if (*(longlong *)(piVar18 + 4) == *(longlong *)(piVar18 + 6)) {
                        *(char *)local_7e0 = '\0';
                      }
                      else {
                        pcVar25 = *(char **)(piVar18 + 4);
                        puVar24 = local_7e0;
                        do {
                          cVar2 = *pcVar25;
                          *(char *)puVar24 = cVar2;
                          pcVar25 = pcVar25 + 1;
                          puVar24 = (ushort *)((longlong)puVar24 + 1);
                        } while (cVar2 != '\0');
                      }
                    }
                    local_7d8 = (ushort *)((longlong)local_7d8 + -1);
                    *(int *)(param_1 + 0x560) = *(int *)(param_1 + 0x560) + 1;
                    uVar37 = (ulonglong)*(int *)(param_1 + 0x564);
                    puVar33 = (undefined8 *)local_798[1];
                    puVar30 = local_798;
                    puVar31 = puVar33;
                    if (*(char *)((longlong)puVar33 + 0x19) == '\0') {
                      do {
                        puVar29 = puVar31;
                        puVar24 = local_7e0;
                        for (pcVar25 = (char *)puVar29[4]; pcVar25 != (char *)puVar29[5];
                            pcVar25 = pcVar25 + 1) {
                          if (puVar24 == local_7d8) {
                            if (pcVar25 != (char *)puVar29[5]) goto LAB_18002fb74;
                            break;
                          }
                          if (*pcVar25 < (char)*puVar24) goto LAB_18002fb6e;
                          if ((char)*puVar24 < *pcVar25) goto LAB_18002fb74;
                          puVar24 = (ushort *)((longlong)puVar24 + 1);
                        }
                        if (puVar24 == local_7d8) {
LAB_18002fb74:
                          puVar31 = (undefined8 *)*puVar29;
                        }
                        else {
LAB_18002fb6e:
                          puVar31 = (undefined8 *)puVar29[2];
                          puVar29 = puVar30;
                        }
                        puVar30 = puVar29;
                      } while (*(char *)((longlong)puVar31 + 0x19) == '\0');
                      if (puVar29 == local_798) goto LAB_18002fbd4;
                      pcVar25 = (char *)puVar29[4];
                      for (puVar24 = local_7e0; puVar24 != local_7d8;
                          puVar24 = (ushort *)((longlong)puVar24 + 1)) {
                        if (pcVar25 == (char *)puVar29[5]) {
                          if (puVar24 != local_7d8) goto LAB_18002fbc4;
                          break;
                        }
                        if ((char)*puVar24 < *pcVar25) goto LAB_18002fbd4;
                        if (*pcVar25 < (char)*puVar24) goto LAB_18002fbc4;
                        pcVar25 = pcVar25 + 1;
                      }
                      if (pcVar25 != (char *)puVar29[5]) goto LAB_18002fbd4;
LAB_18002fbc4:
                      local_6a8 = puVar29;
                      ppuVar19 = &local_6a8;
                    }
                    else {
LAB_18002fbd4:
                      local_6b0 = local_798;
                      ppuVar19 = &local_6b0;
                    }
                    if ((*ppuVar19 == local_798) || (uVar22 = (*ppuVar19)[7], uVar37 <= uVar22)) {
                      cVar2 = *(char *)((longlong)puVar33 + 0x19);
                      puVar31 = local_798;
                      while (puVar30 = puVar33, cVar2 == '\0') {
                        puVar24 = local_7e0;
                        for (pcVar25 = (char *)puVar30[4]; pcVar25 != (char *)puVar30[5];
                            pcVar25 = pcVar25 + 1) {
                          if (puVar24 == local_7d8) {
                            if (pcVar25 != (char *)puVar30[5]) goto LAB_18002fc54;
                            break;
                          }
                          if (*pcVar25 < (char)*puVar24) goto LAB_18002fc4e;
                          if ((char)*puVar24 < *pcVar25) goto LAB_18002fc54;
                          puVar24 = (ushort *)((longlong)puVar24 + 1);
                        }
                        if (puVar24 == local_7d8) {
LAB_18002fc54:
                          puVar33 = (undefined8 *)*puVar30;
                        }
                        else {
LAB_18002fc4e:
                          puVar33 = (undefined8 *)puVar30[2];
                          puVar30 = puVar31;
                        }
                        cVar2 = *(char *)((longlong)puVar33 + 0x19);
                        puVar31 = puVar30;
                      }
                      if (puVar31 == local_798) {
LAB_18002fca0:
                        local_7f0 = &local_7e0;
                        local_818 = FUN_180038470(&local_798);
                        FUN_1800384f0(&local_798,&local_688,puVar31,local_818 + 0x20);
                        puVar31 = local_688;
                      }
                      else {
                        pcVar25 = (char *)puVar31[4];
                        for (puVar24 = local_7e0; puVar24 != local_7d8;
                            puVar24 = (ushort *)((longlong)puVar24 + 1)) {
                          if (pcVar25 == (char *)puVar31[5]) {
                            if (puVar24 != local_7d8) goto LAB_18002fcdb;
                            break;
                          }
                          if ((char)*puVar24 < *pcVar25) goto LAB_18002fca0;
                          if (*pcVar25 < (char)*puVar24) goto LAB_18002fcdb;
                          pcVar25 = pcVar25 + 1;
                        }
                        if (pcVar25 != (char *)puVar31[5]) goto LAB_18002fca0;
                      }
LAB_18002fcdb:
                      plVar43 = local_708;
                      puVar31[7] = uVar37;
                      FUN_180032be0(local_708,&local_6f0);
                      FUN_180030f00(*plVar43 + 0x18 + uVar37 * 0x38,&local_7e0);
                      *(undefined1 *)(uVar37 * 0x38 + 0x30 + *plVar43) = 0;
                      puVar5[-0x8d] = uVar37;
                      *(int *)(local_7e8 + 0x564) = *(int *)(local_7e8 + 0x564) + 1;
                    }
                    else {
                      puVar5[-0x8d] = uVar22;
                    }
                  }
                  else {
                    puVar27 = local_7f8;
                    if (iVar17 != 4) goto LAB_18003013a;
                    *(undefined2 *)(puVar5 + -0xaf) = 0xfd;
                    *(undefined1 *)((longlong)puVar5 - 0x576) = 1;
                    *(undefined2 *)(puVar5 + -0x8e) = uVar36;
                    *(undefined2 *)((longlong)puVar5 - 0x46e) = uVar38;
                    if (*piVar18 == 3) {
                      lVar26 = *(longlong *)(piVar18 + 6) - *(longlong *)(piVar18 + 4);
                    }
                    else {
                      lVar26 = *(longlong *)(piVar18 + 0xc) - *(longlong *)(piVar18 + 10) >> 1;
                    }
                    FUN_180032530(&local_7e0,lVar26);
                    if (*piVar18 == 4) {
                      if (*(longlong *)(piVar18 + 10) == *(longlong *)(piVar18 + 0xc)) {
                        *local_7e0 = 0;
                      }
                      else {
                        puVar24 = *(ushort **)(piVar18 + 10);
                        puVar23 = local_7e0;
                        do {
                          uVar3 = *puVar24;
                          *puVar23 = uVar3;
                          puVar24 = puVar24 + 1;
                          puVar23 = puVar23 + 1;
                        } while (uVar3 != 0);
                      }
                    }
                    local_7d8 = local_7d8 + -1;
                    *(int *)(param_1 + 0x560) = *(int *)(param_1 + 0x560) + 1;
                    lVar26 = *(longlong *)(param_1 + 0x570) - *(longlong *)(param_1 + 0x568);
                    puVar24 = SUB168(SEXT816(0x4924924924924925) * SEXT816(lVar26),8);
                    uVar37 = lVar26 / 0x38;
                    puVar33 = (undefined8 *)local_7a8[1];
                    puVar30 = local_7a8;
                    puVar31 = puVar33;
                    if (*(char *)((longlong)puVar33 + 0x19) == '\0') {
                      do {
                        puVar29 = puVar31;
                        puVar23 = local_7e0;
                        for (puVar24 = (ushort *)puVar29[4]; puVar24 != (ushort *)puVar29[5];
                            puVar24 = puVar24 + 1) {
                          if (puVar23 == local_7d8) {
                            if (puVar24 != (ushort *)puVar29[5]) goto LAB_18002f888;
                            break;
                          }
                          if (*puVar24 < *puVar23) goto LAB_18002f882;
                          if (*puVar23 < *puVar24) goto LAB_18002f888;
                          puVar23 = puVar23 + 1;
                        }
                        if (puVar23 == local_7d8) {
LAB_18002f888:
                          puVar31 = (undefined8 *)*puVar29;
                        }
                        else {
LAB_18002f882:
                          puVar31 = (undefined8 *)puVar29[2];
                          puVar29 = puVar30;
                        }
                        puVar30 = puVar29;
                      } while (*(char *)((longlong)puVar31 + 0x19) == '\0');
                      if (puVar29 == local_7a8) goto LAB_18002f8f2;
                      puVar23 = (ushort *)puVar29[4];
                      for (puVar24 = local_7e0; puVar24 != local_7d8; puVar24 = puVar24 + 1) {
                        if (puVar23 == (ushort *)puVar29[5]) {
                          if (puVar24 != local_7d8) goto LAB_18002f8e2;
                          break;
                        }
                        if (*puVar24 < *puVar23) goto LAB_18002f8f2;
                        if (*puVar23 < *puVar24) goto LAB_18002f8e2;
                        puVar23 = puVar23 + 1;
                      }
                      if (puVar23 != (ushort *)puVar29[5]) goto LAB_18002f8f2;
LAB_18002f8e2:
                      local_6b8 = puVar29;
                      ppuVar19 = &local_6b8;
                    }
                    else {
LAB_18002f8f2:
                      local_698 = local_7a8;
                      ppuVar19 = &local_698;
                    }
                    if ((*ppuVar19 == local_7a8) || (uVar22 = (*ppuVar19)[7], uVar37 <= uVar22)) {
                      cVar2 = *(char *)((longlong)puVar33 + 0x19);
                      puVar31 = local_7a8;
                      while (puVar30 = puVar33, cVar2 == '\0') {
                        puVar23 = local_7e0;
                        for (puVar24 = (ushort *)puVar30[4]; puVar24 != (ushort *)puVar30[5];
                            puVar24 = puVar24 + 1) {
                          if (puVar23 == local_7d8) {
                            if (puVar24 != (ushort *)puVar30[5]) goto LAB_18002f978;
                            break;
                          }
                          if (*puVar24 < *puVar23) goto LAB_18002f972;
                          if (*puVar23 < *puVar24) goto LAB_18002f978;
                          puVar23 = puVar23 + 1;
                        }
                        if (puVar23 == local_7d8) {
LAB_18002f978:
                          puVar33 = (undefined8 *)*puVar30;
                        }
                        else {
LAB_18002f972:
                          puVar33 = (undefined8 *)puVar30[2];
                          puVar30 = puVar31;
                        }
                        cVar2 = *(char *)((longlong)puVar33 + 0x19);
                        puVar31 = puVar30;
                      }
                      if (puVar31 == local_7a8) {
LAB_18002f9c8:
                        local_7f0 = &local_7e0;
                        local_818 = FUN_1800388e0(&local_7a8,puVar24,&local_7f0);
                        FUN_180038960(&local_7a8,&local_690,puVar31,local_818 + 0x20);
                        puVar31 = local_690;
                      }
                      else {
                        puVar23 = (ushort *)puVar31[4];
                        for (puVar41 = local_7e0; puVar41 != local_7d8; puVar41 = puVar41 + 1) {
                          if (puVar23 == (ushort *)puVar31[5]) {
                            if (puVar41 != local_7d8) goto LAB_18002fa03;
                            break;
                          }
                          uVar3 = *puVar41;
                          puVar24 = (ushort *)(ulonglong)uVar3;
                          if (uVar3 < *puVar23) goto LAB_18002f9c8;
                          if (*puVar23 < uVar3) goto LAB_18002fa03;
                          puVar23 = puVar23 + 1;
                        }
                        if (puVar23 != (ushort *)puVar31[5]) goto LAB_18002f9c8;
                      }
LAB_18002fa03:
                      plVar43 = local_708;
                      puVar31[7] = uVar37;
                      FUN_180032be0(local_708,&local_6f0);
                      FUN_180032600(*plVar43 + uVar37 * 0x38,&local_7e0);
                      *(undefined1 *)(uVar37 * 0x38 + 0x30 + *plVar43) = 1;
                      puVar5[-0x8d] = uVar37;
                      *(int *)(local_7e8 + 0x564) = *(int *)(local_7e8 + 0x564) + 1;
                    }
                    else {
                      puVar5[-0x8d] = uVar22;
                    }
                  }
                  lVar26 = local_800;
                  puVar27 = local_7f8;
                  uVar37 = local_7b0;
                  if (local_7e0 != (ushort *)0x0) {
                    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_7e0);
                    operator_delete(local_7e0);
                    lVar26 = local_800;
                    puVar27 = local_7f8;
                    uVar37 = local_7b0;
                  }
                }
              }
LAB_18003013a:
              local_7f0 = (ushort **)((longlong)ppuVar40 + 1);
              ppuVar40 = local_7c8;
              param_1 = local_7e8;
            } while (local_7f0 < local_7c8);
          }
          local_7b0 = uVar37 + 1;
          plVar39 = local_718;
        } while (local_7b0 < local_700);
        plVar43 = (longlong *)(param_1 + 0x670);
        lVar34 = local_6f8;
      }
      if (*(longlong *)(lVar34 + 0xb8 + *plVar43) == 100000) {
        *(undefined8 *)(lVar34 + 0xb8 + *plVar43) = 0;
        *(undefined8 *)(lVar34 + 0x138 + *plVar43) = 0;
        lVar26 = *plVar43;
        iVar17 = (*(int *)(lVar34 + 0xc0 + lVar26) - *(int *)(lVar34 + 0xb8 + lVar26)) + -1;
        FUN_1800323a0(lVar26 + 0xd0 + lVar34,
                      (longlong)(((int)(iVar17 + (iVar17 >> 0x1f & 0x1fU)) >> 5) + 1));
      }
      if (*(short *)(lVar34 + 0x148 + *plVar43) == 1000) {
        *(undefined2 *)(lVar34 + 0x148 + *plVar43) = 0;
      }
      local_710 = local_710 + 1;
    } while (local_710 < local_6a0);
  }
  FUN_180036fc0(&local_7a8,&local_7b8,*local_7a8,local_7a8);
  operator_delete(local_7a8);
  FUN_180036fc0(&local_798,&local_7b8,*local_798,local_798);
  operator_delete(local_798);
  if (pvStack_6d8 != (void *)0x0) {
    std::_Container_base0::_Orphan_all((_Container_base0 *)&pvStack_6d8);
    operator_delete(pvStack_6d8);
    pvStack_6d8 = (void *)0x0;
    local_6d0 = 0;
    uStack_6c8 = 0;
  }
  if (local_6f0 != (void *)0x0) {
    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_6f0);
    operator_delete(local_6f0);
    local_6f0 = (void *)0x0;
    uStack_6e8 = 0;
    local_6e0 = 0;
  }
  local_778 = YExcel::Record::vftable;
  if (local_740 != (void *)0x0) {
    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_740);
    operator_delete(local_740);
    local_740 = (void *)0x0;
    local_738 = 0;
    uStack_730 = 0;
  }
  if (local_768 != (void *)0x0) {
    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_768);
    operator_delete(local_768);
    local_768 = (void *)0x0;
    uStack_760 = 0;
    local_758 = 0;
  }
  FUN_18002c780(local_5d8);
  FUN_18002d010(&local_678);
  return;
}

