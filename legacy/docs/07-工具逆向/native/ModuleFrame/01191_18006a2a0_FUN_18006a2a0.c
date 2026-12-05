
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18006a2a0(undefined8 param_1,undefined8 param_2,longlong *param_3,longlong param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  undefined1 *puVar8;
  longlong lVar9;
  longlong *plVar10;
  u_long uVar11;
  int iVar12;
  uint uVar13;
  void *pvVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined1 *puVar17;
  undefined8 *puVar18;
  u_long *puVar19;
  undefined8 *puVar20;
  undefined8 *puVar21;
  longlong lVar22;
  ulonglong uVar24;
  ulonglong uVar25;
  longlong lVar26;
  undefined1 uVar27;
  undefined1 auStack_1f8 [32];
  longlong local_1d8;
  undefined8 local_1d0;
  undefined4 local_1c8;
  undefined8 *local_1c0;
  undefined1 local_1b8;
  int local_1b4;
  int local_1b0;
  int local_1ac;
  longlong local_1a8;
  longlong *local_1a0;
  u_long *local_198;
  longlong *plStack_190;
  void *local_188;
  longlong *plStack_180;
  u_long *local_178;
  longlong *plStack_170;
  u_long *local_168;
  longlong *local_160;
  u_long *local_158;
  longlong *local_150;
  int local_148;
  undefined8 local_140;
  longlong local_138;
  longlong *local_130;
  longlong local_128;
  undefined8 *local_120;
  undefined1 *local_118;
  undefined8 local_110;
  undefined1 local_108;
  undefined7 uStack_107;
  ulonglong local_f8;
  ulonglong local_f0;
  void *local_e8 [3];
  ulonglong local_d0;
  char local_c8 [128];
  ulonglong local_48;
  longlong lVar23;
  
  local_110 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1f8;
  local_1b4 = 0;
  local_140 = param_2;
  local_138 = param_4;
  pvVar14 = operator_new(0x40000);
  local_188 = (void *)0x0;
  plStack_180 = (longlong *)0x0;
  FUN_180071f20(&local_188,pvVar14,local_1b8);
  local_1b0 = 0;
  local_1ac = 0;
  local_198 = (u_long *)0x0;
  plStack_190 = (longlong *)0x0;
  puVar15 = (undefined8 *)*param_3;
  puVar6 = (undefined8 *)*puVar15;
  iVar12 = 0;
  uVar27 = local_1b8;
  do {
    if (puVar6 == puVar15) {
LAB_18006a9c3:
      plVar10 = plStack_190;
      if (plStack_190 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_190 + 1;
        lVar26 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar26 == 1) {
          (**(code **)*plStack_190)(plStack_190);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          iVar3 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar3 == 1) {
            (**(code **)(*plStack_190 + 8))();
          }
        }
      }
      plVar10 = plStack_180;
      if (plStack_180 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_180 + 1;
        lVar26 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar26 == 1) {
          (**(code **)*plStack_180)(plStack_180);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          iVar3 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar3 == 1) {
            (**(code **)(*plStack_180 + 8))();
          }
        }
      }
      return iVar12;
    }
    uVar5 = *(undefined4 *)((longlong)puVar6 + 0x1c);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180108f30(&DAT_1802b2890,&local_1a8,uVar5);
    lVar26 = local_1a8;
    if ((local_1a8 != 0) && (*(int *)(local_1a8 + 0x50) != 100000)) {
      local_1b4 = FUN_1800e1110(local_1a8,local_188,0x40000,&local_1b0);
      iVar12 = local_1b0;
      if ((local_1b4 == 0) || (local_1b4 == -0x1fffffee)) {
        local_1ac = local_1b0;
        if (DAT_1802b22a0 == 1) {
          local_1ac = local_1b0 + 4;
        }
        pvVar14 = operator_new((longlong)local_1ac);
        local_178 = (u_long *)0x0;
        plStack_170 = (longlong *)0x0;
        FUN_180071f20(&local_178,pvVar14,uVar27);
        plVar1 = plStack_170;
        local_198 = local_178;
        plVar10 = plStack_190;
        plStack_170 = (longlong *)0x0;
        local_168 = local_178;
        local_178 = (u_long *)0x0;
        local_160 = plStack_190;
        plStack_190 = plVar1;
        if (plVar10 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar10 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          lVar26 = local_1a8;
          iVar12 = local_1b0;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar10)(plVar10);
            LOCK();
            piVar2 = (int *)((longlong)plVar10 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            lVar26 = local_1a8;
            iVar12 = local_1b0;
            if (*piVar2 == 0) {
              (**(code **)(*local_160 + 8))();
              lVar26 = local_1a8;
              iVar12 = local_1b0;
            }
          }
        }
        puVar19 = local_168;
        if (DAT_1802b22a0 == 1) {
          uVar11 = htonl(local_1ac - 4);
          *puVar19 = uVar11;
          puVar19 = puVar19 + 1;
        }
        if (local_1b4 != 0) {
          if (local_1b4 == -0x1fffffee) {
            local_1b4 = FUN_1800e1110(lVar26,puVar19,iVar12,&local_1b0);
          }
          goto LAB_18006a4d0;
        }
        memcpy(puVar19,local_188,(longlong)iVar12);
      }
      else {
LAB_18006a4d0:
        iVar12 = local_1b4;
        if (local_1b4 != 0) {
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = (longlong *)0x0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          plVar10 = DAT_1802b2240;
          lVar26 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar26 == 0) {
            if (plVar10 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar10 + 1;
              lVar26 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)lVar26 == 1) {
                (**(code **)*plVar10)(plVar10);
                LOCK();
                piVar2 = (int *)((longlong)plVar10 + 0xc);
                iVar3 = *piVar2;
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (iVar3 == 1) {
                  (**(code **)(*plVar10 + 8))(plVar10);
                }
              }
            }
          }
          else {
            iVar3 = *(int *)(lVar26 + 0x40);
            if (plVar10 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar10 + 1;
              lVar26 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)lVar26 == 1) {
                (**(code **)*plVar10)(plVar10);
                LOCK();
                piVar2 = (int *)((longlong)plVar10 + 0xc);
                iVar12 = *piVar2;
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (iVar12 == 1) {
                  (**(code **)(*plVar10 + 8))(plVar10);
                }
              }
            }
            iVar12 = local_1b4;
            if (iVar3 < 5) {
              puVar15 = (undefined8 *)FUN_18008f870(local_e8,local_1b4);
              if (0xf < (ulonglong)puVar15[3]) {
                puVar15 = (undefined8 *)*puVar15;
              }
              uVar5 = *(undefined4 *)(local_1a8 + 0x50);
              if ((DAT_1802b2218 & 1) == 0) {
                DAT_1802b2218 = DAT_1802b2218 | 1;
                _DAT_1802b2230 = 1;
                DAT_1802b2238 = 0;
                DAT_1802b2240 = (longlong *)0x0;
                uRam00000001802b2248 = 0;
                DAT_1802b2250 = 0;
                uRam00000001802b2258 = 0;
                DAT_1802b2260 = 0;
                uRam00000001802b2268 = 0;
                _DAT_1802b2270 = 0;
                atexit(thunk_FUN_18001da80);
              }
              local_1d0 = FUN_180006450(local_140);
              local_1d8 = CONCAT44(local_1d8._4_4_,0x1e06);
              local_1c8 = uVar5;
              local_1c0 = puVar15;
              FUN_180015b40(&DAT_1802b2230,4,
                            "[%s@%d] %s Export procedure[%d] data failed, error code=%s",
                            "CControlDelegate::SaveProcedureDataToMem");
              iVar12 = local_1b4;
              if (0xf < local_d0) {
                operator_delete(local_e8[0]);
                iVar12 = local_1b4;
              }
            }
          }
          plVar10 = local_1a0;
          if (local_1a0 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_1a0 + 1;
            lVar26 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar26 == 1) {
              (**(code **)*local_1a0)(local_1a0);
              LOCK();
              piVar2 = (int *)((longlong)plVar10 + 0xc);
              iVar3 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*local_1a0 + 8))();
              }
            }
          }
          goto LAB_18006a9c3;
        }
      }
      local_c8[0] = '\0';
      memset(local_c8 + 1,0,0x7f);
      sprintf_s(local_c8,0x80,"procedure-%d-data");
      lVar26 = local_138;
      local_128 = local_138 + 0x18;
      iVar12 = _Mtx_lock();
      if (iVar12 != 0) {
        std::_Throw_C_error(iVar12);
      }
      local_f0 = 0xf;
      local_f8 = 0;
      local_108 = 0;
      if (local_c8[0] == '\0') {
        lVar22 = 0;
      }
      else {
        lVar23 = -1;
        do {
          lVar22 = lVar23 + 1;
          lVar9 = lVar23 + 1;
          lVar23 = lVar22;
        } while (local_c8[lVar9] != '\0');
      }
      FUN_180006300(&local_108,local_c8,lVar22);
      if (plStack_190 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_190 + 1) = (int)plStack_190[1] + 1;
        UNLOCK();
      }
      puVar18 = *(undefined8 **)(lVar26 + 8);
      puVar8 = (undefined1 *)CONCAT71(uStack_107,local_108);
      cVar4 = *(char *)((longlong)puVar18[1] + 0x19);
      plVar10 = (longlong *)(lVar26 + 8);
      puVar21 = puVar18;
      puVar20 = (undefined8 *)puVar18[1];
      local_150 = plStack_190;
      local_158 = local_198;
      local_148 = local_1ac;
      uVar25 = local_f8;
      while (local_130 = plVar10, cVar4 == '\0') {
        puVar16 = puVar20 + 4;
        puVar17 = &local_108;
        if (0xf < local_f0) {
          puVar17 = puVar8;
        }
        uVar7 = puVar20[6];
        if (0xf < (ulonglong)puVar20[7]) {
          puVar16 = (undefined8 *)*puVar16;
        }
        uVar24 = uVar25;
        if (uVar7 < uVar25) {
          uVar24 = uVar7;
        }
        if (uVar24 == 0) {
          uVar13 = 0;
        }
        else {
          uVar13 = memcmp(puVar16,puVar17,uVar24);
          uVar25 = local_f8;
        }
        if (uVar13 == 0) {
          if (uVar7 < uVar25) {
            uVar13 = 0xffffffff;
          }
          else {
            uVar13 = (uint)(uVar7 != uVar25);
          }
        }
        if ((int)uVar13 < 0) {
          puVar16 = (undefined8 *)puVar20[2];
          puVar20 = puVar21;
        }
        else {
          puVar16 = (undefined8 *)*puVar20;
        }
        puVar8 = (undefined1 *)CONCAT71(uStack_107,local_108);
        plVar10 = local_130;
        puVar21 = puVar20;
        puVar20 = puVar16;
        uVar27 = local_1b8;
        cVar4 = *(char *)((longlong)puVar16 + 0x19);
      }
      if (puVar21 == puVar18) {
LAB_18006a69c:
        local_118 = &local_108;
        local_1d8 = FUN_180071f90(plVar10);
        FUN_180072000(plVar10,&local_120,puVar21,local_1d8 + 0x20);
        puVar21 = local_120;
      }
      else {
        puVar18 = puVar21 + 4;
        uVar7 = puVar21[6];
        if (0xf < (ulonglong)puVar21[7]) {
          puVar18 = (undefined8 *)*puVar18;
        }
        puVar17 = &local_108;
        if (0xf < local_f0) {
          puVar17 = puVar8;
        }
        uVar24 = uVar7;
        if (uVar25 < uVar7) {
          uVar24 = uVar25;
        }
        if (uVar24 == 0) {
          uVar13 = 0;
        }
        else {
          uVar13 = memcmp(puVar17,puVar18,uVar24);
          uVar25 = local_f8;
        }
        if (uVar13 == 0) {
          if (uVar25 < uVar7) {
            uVar13 = 0xffffffff;
          }
          else {
            uVar13 = (uint)(uVar25 != uVar7);
          }
        }
        if ((int)uVar13 < 0) goto LAB_18006a69c;
      }
      FUN_18001d870(puVar21 + 8,&local_158);
      plVar10 = local_150;
      *(int *)(puVar21 + 10) = local_148;
      if (local_150 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_150 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_150)(local_150);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_150 + 8))();
          }
        }
      }
      if (0xf < local_f0) {
        operator_delete((void *)CONCAT71(uStack_107,local_108));
      }
      iVar12 = _Mtx_unlock(local_128);
      if (iVar12 != 0) {
        std::_Throw_C_error(iVar12);
      }
    }
    plVar10 = local_1a0;
    if (local_1a0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_1a0 + 1;
      lVar26 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar26 == 1) {
        (**(code **)*local_1a0)(local_1a0);
        LOCK();
        piVar2 = (int *)((longlong)plVar10 + 0xc);
        iVar12 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar12 == 1) {
          (**(code **)(*local_1a0 + 8))();
        }
      }
    }
    iVar12 = local_1b4;
    if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
      puVar18 = (undefined8 *)puVar6[2];
      if (*(char *)((longlong)puVar18 + 0x19) == '\0') {
        cVar4 = *(char *)((longlong)*puVar18 + 0x19);
        puVar6 = puVar18;
        puVar18 = (undefined8 *)*puVar18;
        while (cVar4 == '\0') {
          cVar4 = *(char *)((longlong)*puVar18 + 0x19);
          puVar6 = puVar18;
          puVar18 = (undefined8 *)*puVar18;
        }
      }
      else {
        cVar4 = *(char *)((longlong)puVar6[1] + 0x19);
        puVar21 = (undefined8 *)puVar6[1];
        puVar18 = puVar6;
        while ((puVar6 = puVar21, cVar4 == '\0' && (puVar18 == (undefined8 *)puVar6[2]))) {
          cVar4 = *(char *)((longlong)puVar6[1] + 0x19);
          puVar21 = (undefined8 *)puVar6[1];
          puVar18 = puVar6;
        }
      }
    }
  } while( true );
}

