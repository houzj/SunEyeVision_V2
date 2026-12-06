
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_180052b50(undefined8 param_1,u_long *param_2,u_long *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  ulonglong uVar6;
  uint uVar7;
  u_long uVar8;
  u_long uVar9;
  void *pvVar10;
  u_long *puVar11;
  undefined8 *_Buf1;
  undefined1 *puVar12;
  char *pcVar13;
  undefined1 *_Buf2;
  undefined8 *puVar14;
  u_long *puVar15;
  u_long *puVar16;
  undefined8 *puVar17;
  longlong lVar18;
  ulonglong uVar19;
  longlong lVar20;
  ulonglong uVar21;
  ulonglong uVar22;
  longlong *plVar23;
  undefined8 *puVar24;
  __uint64 _Size;
  undefined1 auStack_1d8 [32];
  longlong local_1b8;
  undefined8 *local_1b0;
  u_long local_1a8;
  undefined1 local_198;
  int local_194;
  u_long *local_190;
  u_long *local_188;
  longlong local_180;
  undefined8 local_178;
  longlong *plStack_170;
  void *local_168;
  longlong *plStack_160;
  u_long *local_158;
  void *local_150;
  longlong *local_148;
  u_long local_140;
  undefined8 local_138;
  longlong *local_130;
  u_long local_128;
  undefined1 *local_120;
  undefined1 *local_118;
  u_long *local_110;
  undefined8 *local_108;
  undefined8 local_100;
  undefined1 local_f8;
  undefined7 uStack_f7;
  ulonglong local_e8;
  ulonglong local_e0;
  undefined1 local_d8;
  undefined7 uStack_d7;
  ulonglong local_c8;
  ulonglong local_c0;
  undefined8 local_b8;
  undefined8 uStack_b0;
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined8 local_98;
  undefined8 uStack_90;
  undefined8 local_88;
  undefined8 uStack_80;
  undefined8 local_78;
  undefined8 uStack_70;
  undefined8 local_68;
  undefined8 uStack_60;
  u_long local_58;
  u_long uStack_54;
  u_long uStack_50;
  u_long uStack_4c;
  u_long local_48;
  u_long uStack_44;
  u_long uStack_40;
  u_long uStack_3c;
  ulonglong local_38;
  
  local_100 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  local_188 = param_3;
  local_158 = param_2;
  if (DAT_1802b22a0 == 1) {
    *param_3 = *param_2;
    local_194 = 0;
    if (0 < (int)param_2[1]) {
      param_3 = param_3 + 2;
      local_180 = 0;
      local_190 = param_3;
      do {
        lVar20 = local_180;
        lVar18 = 0;
        local_178 = 0;
        plStack_170 = (longlong *)0x0;
        FUN_180071f20(&local_178,*(undefined8 *)(*(longlong *)(param_2 + 2) + 0x200 + local_180));
        pcVar13 = (char *)(*(longlong *)(param_2 + 2) + lVar20);
        local_e0 = 0xf;
        local_e8 = 0;
        local_f8 = 0;
        if (*pcVar13 != '\0') {
          lVar18 = -1;
          do {
            lVar18 = lVar18 + 1;
          } while (pcVar13[lVar18] != '\0');
        }
        FUN_180006300(&local_f8,pcVar13,lVar18);
        uVar22 = local_e0;
        uVar6 = local_e8;
        plVar23 = plStack_170;
        lVar18 = *(longlong *)(param_2 + 2);
        if (plStack_170 != (longlong *)0x0) {
          LOCK();
          *(int *)(plStack_170 + 1) = (int)plStack_170[1] + 1;
          UNLOCK();
        }
        local_130 = plStack_170;
        local_138 = local_178;
        local_128 = *(u_long *)(lVar18 + 0x208 + lVar20);
        puVar16 = *(u_long **)param_3;
        local_188 = puVar16;
        if (*(char *)((longlong)*(u_long **)(puVar16 + 2) + 0x19) == '\0') {
          puVar12 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
          puVar15 = puVar16;
          puVar11 = *(u_long **)(puVar16 + 2);
          do {
            puVar16 = puVar11;
            puVar11 = puVar16 + 8;
            _Buf2 = &local_f8;
            if (0xf < uVar22) {
              _Buf2 = puVar12;
            }
            uVar19 = *(ulonglong *)(puVar16 + 0xc);
            if (0xf < *(ulonglong *)(puVar16 + 0xe)) {
              puVar11 = *(u_long **)puVar11;
            }
            uVar21 = uVar6;
            if (uVar19 < uVar6) {
              uVar21 = uVar19;
            }
            if (uVar21 == 0) {
              uVar7 = 0;
            }
            else {
              uVar7 = memcmp(puVar11,_Buf2,uVar21);
            }
            if (uVar7 == 0) {
              if (uVar19 < uVar6) {
                uVar7 = 0xffffffff;
              }
              else {
                uVar7 = (uint)(uVar19 != uVar6);
              }
            }
            if ((int)uVar7 < 0) {
              puVar11 = *(u_long **)(puVar16 + 4);
              puVar16 = puVar15;
            }
            else {
              puVar11 = *(u_long **)puVar16;
            }
            puVar15 = puVar16;
            param_2 = local_158;
          } while (*(char *)((longlong)puVar11 + 0x19) == '\0');
        }
        if (puVar16 == local_188) {
LAB_180052db2:
          param_3 = local_190;
          local_118 = &local_f8;
          local_1b8 = FUN_180071f90(local_190);
          FUN_180072000(param_3,&local_110,puVar16,local_1b8 + 0x20);
          puVar16 = local_110;
        }
        else {
          puVar11 = puVar16 + 8;
          uVar22 = *(ulonglong *)(puVar16 + 0xc);
          if (0xf < *(ulonglong *)(puVar16 + 0xe)) {
            puVar11 = *(u_long **)puVar11;
          }
          puVar12 = &local_f8;
          if (0xf < local_e0) {
            puVar12 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
          }
          uVar19 = uVar22;
          if (uVar6 < uVar22) {
            uVar19 = uVar6;
          }
          if (uVar19 == 0) {
            uVar7 = 0;
          }
          else {
            uVar7 = memcmp(puVar12,puVar11,uVar19);
          }
          if (uVar7 == 0) {
            if (uVar6 < uVar22) {
              uVar7 = 0xffffffff;
            }
            else {
              uVar7 = (uint)(uVar6 != uVar22);
            }
          }
          param_3 = local_190;
          if ((int)uVar7 < 0) goto LAB_180052db2;
        }
        FUN_18001d870(puVar16 + 0x10,&local_138);
        plVar3 = local_130;
        puVar16[0x14] = local_128;
        if (local_130 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_130 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          plVar23 = plStack_170;
          if ((int)*plVar1 == 0) {
            (**(code **)*local_130)(local_130);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar23 = plStack_170;
            if (*piVar2 == 0) {
              (**(code **)(*local_130 + 8))();
              plVar23 = plStack_170;
            }
          }
        }
        if (0xf < local_e0) {
          operator_delete((void *)CONCAT71(uStack_f7,local_f8));
        }
        plVar3 = plStack_170;
        if (plVar23 != (longlong *)0x0) {
          LOCK();
          plVar23 = plVar23 + 1;
          *(int *)plVar23 = (int)*plVar23 + -1;
          UNLOCK();
          if ((int)*plVar23 == 0) {
            (**(code **)*plStack_170)(plStack_170);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_170 + 8))();
            }
          }
        }
        local_194 = local_194 + 1;
        local_180 = local_180 + 0x210;
      } while (local_194 < (int)param_2[1]);
    }
  }
  else {
    uVar8 = ntohl(*param_2);
    *param_3 = uVar8;
    uVar9 = ntohl(param_2[1]);
    local_190 = (u_long *)CONCAT44(local_190._4_4_,uVar9);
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
    plVar23 = DAT_1802b2240;
    lVar20 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar20 == 0) {
      if (plVar23 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar23 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plVar23)(plVar23);
          LOCK();
          piVar2 = (int *)((longlong)plVar23 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar23 + 8))(plVar23);
          }
        }
      }
    }
    else {
      iVar4 = *(int *)(lVar20 + 0x40);
      if (plVar23 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar23 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plVar23)(plVar23);
          LOCK();
          piVar2 = (int *)((longlong)plVar23 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar23 + 8))(plVar23);
          }
        }
      }
      if (iVar4 < 2) {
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
        local_1b0 = (undefined8 *)CONCAT44(local_1b0._4_4_,uVar8);
        local_1b8 = CONCAT44(local_1b8._4_4_,0xe96);
        local_1a8 = uVar9;
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Solution file version=%d, module number=%d",
                      "CControlDelegate::ReadDataToCache");
      }
    }
    local_b8 = local_b8 & 0xffffffffffffff00;
    memset((void *)((longlong)&local_b8 + 1),0,0x7f);
    puVar16 = param_2 + 2;
    for (local_194 = 0; lVar20 = 0, local_194 < (int)uVar9; local_194 = local_194 + 1) {
      local_b8 = *(ulonglong *)puVar16;
      uStack_b0 = *(undefined8 *)(puVar16 + 2);
      local_a8 = *(undefined8 *)(puVar16 + 4);
      uStack_a0 = *(undefined8 *)(puVar16 + 6);
      local_98 = *(undefined8 *)(puVar16 + 8);
      uStack_90 = *(undefined8 *)(puVar16 + 10);
      local_88 = *(undefined8 *)(puVar16 + 0xc);
      uStack_80 = *(undefined8 *)(puVar16 + 0xe);
      local_78 = *(undefined8 *)(puVar16 + 0x10);
      uStack_70 = *(undefined8 *)(puVar16 + 0x12);
      local_68 = *(undefined8 *)(puVar16 + 0x14);
      uStack_60 = *(undefined8 *)(puVar16 + 0x16);
      local_58 = puVar16[0x18];
      uStack_54 = puVar16[0x19];
      uStack_50 = puVar16[0x1a];
      uStack_4c = puVar16[0x1b];
      local_48 = puVar16[0x1c];
      uStack_44 = puVar16[0x1d];
      uStack_40 = puVar16[0x1e];
      uStack_3c = puVar16[0x1f];
      uVar9 = ntohl(puVar16[0x20]);
      _Size = (__uint64)(int)uVar9;
      local_180 = CONCAT44(local_180._4_4_,uVar9);
      pvVar10 = operator_new(_Size);
      local_168 = (void *)0x0;
      plStack_160 = (longlong *)0x0;
      FUN_180071f20(&local_168,pvVar10,local_198);
      pvVar10 = local_168;
      memcpy(local_168,puVar16 + 0x21,_Size);
      local_158 = (u_long *)((longlong)(puVar16 + 0x21) + _Size);
      local_c0 = 0xf;
      local_c8 = 0;
      local_d8 = 0;
      if ((char)local_b8 != '\0') {
        lVar18 = -1;
        do {
          lVar20 = lVar18 + 1;
          lVar5 = lVar18 + 1;
          lVar18 = lVar20;
        } while (*(char *)((longlong)&local_b8 + lVar5) != '\0');
      }
      FUN_180006300(&local_d8,&local_b8,lVar20);
      uVar22 = local_c0;
      uVar6 = local_c8;
      local_150 = pvVar10;
      if (plStack_160 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_160 + 1) = (int)plStack_160[1] + 1;
        UNLOCK();
        local_150 = local_168;
      }
      local_148 = plStack_160;
      puVar14 = *(undefined8 **)(param_3 + 2);
      puVar17 = puVar14;
      puVar24 = (undefined8 *)puVar14[1];
      local_140 = uVar9;
      while (*(char *)((longlong)puVar24 + 0x19) == '\0') {
        _Buf1 = puVar24 + 4;
        puVar12 = &local_d8;
        if (0xf < uVar22) {
          puVar12 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
        }
        uVar19 = puVar24[6];
        if (0xf < (ulonglong)puVar24[7]) {
          _Buf1 = (undefined8 *)*_Buf1;
        }
        uVar21 = uVar6;
        if (uVar19 < uVar6) {
          uVar21 = uVar19;
        }
        if (uVar21 == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = memcmp(_Buf1,puVar12,uVar21);
        }
        if (uVar7 == 0) {
          if (uVar6 <= uVar19) {
            uVar7 = (uint)(uVar19 != uVar6);
            goto LAB_180053247;
          }
LAB_180053253:
          puVar24 = (undefined8 *)puVar24[2];
        }
        else {
LAB_180053247:
          if ((int)uVar7 < 0) goto LAB_180053253;
          puVar17 = puVar24;
          puVar24 = (undefined8 *)*puVar24;
        }
      }
      if (puVar17 == puVar14) {
LAB_1800532b5:
        param_3 = local_188;
        local_120 = &local_d8;
        local_1b8 = FUN_180071f90(local_188 + 2);
        FUN_180072000(param_3 + 2,&local_108,puVar17,local_1b8 + 0x20);
        puVar17 = local_108;
      }
      else {
        puVar14 = puVar17 + 4;
        uVar19 = puVar17[6];
        if (0xf < (ulonglong)puVar17[7]) {
          puVar14 = (undefined8 *)*puVar14;
        }
        puVar12 = &local_d8;
        if (0xf < uVar22) {
          puVar12 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
        }
        uVar22 = uVar19;
        if (uVar6 < uVar19) {
          uVar22 = uVar6;
        }
        if (uVar22 == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = memcmp(puVar12,puVar14,uVar22);
        }
        if (uVar7 == 0) {
          if (uVar6 < uVar19) {
            uVar7 = 0xffffffff;
          }
          else {
            uVar7 = (uint)(uVar6 != uVar19);
          }
        }
        param_3 = local_188;
        if ((int)uVar7 < 0) goto LAB_1800532b5;
      }
      FUN_18001d870(puVar17 + 8,&local_150);
      plVar23 = local_148;
      *(u_long *)(puVar17 + 10) = local_140;
      if (local_148 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_148 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*local_148)(local_148);
          LOCK();
          piVar2 = (int *)((longlong)plVar23 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_148 + 8))();
          }
        }
      }
      if (0xf < local_c0) {
        operator_delete((void *)CONCAT71(uStack_d7,local_d8));
      }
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
      plVar23 = DAT_1802b2240;
      lVar20 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar20 == 0) {
        if (plVar23 != (longlong *)0x0) {
          LOCK();
          plVar3 = plVar23 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*plVar23)(plVar23);
            LOCK();
            piVar2 = (int *)((longlong)plVar23 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar23 + 8))(plVar23);
            }
          }
        }
      }
      else {
        iVar4 = *(int *)(lVar20 + 0x40);
        if (plVar23 != (longlong *)0x0) {
          LOCK();
          plVar3 = plVar23 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*plVar23)(plVar23);
            LOCK();
            piVar2 = (int *)((longlong)plVar23 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar23 + 8))(plVar23);
            }
          }
        }
        if (iVar4 < 3) {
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
          local_1a8 = (u_long)local_180;
          local_1b0 = &local_b8;
          local_1b8 = CONCAT44(local_1b8._4_4_,0xea9);
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Read [%s] --> %d bytes",
                        "CControlDelegate::ReadDataToCache");
        }
      }
      plVar23 = plStack_160;
      if (plStack_160 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_160 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_160)(plStack_160);
          LOCK();
          piVar2 = (int *)((longlong)plVar23 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_160 + 8))();
          }
        }
      }
      puVar16 = local_158;
      uVar9 = (u_long)local_190;
    }
  }
  return 0;
}

