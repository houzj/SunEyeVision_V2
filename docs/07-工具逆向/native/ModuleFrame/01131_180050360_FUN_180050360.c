
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4
FUN_180050360(undefined8 param_1,u_long *param_2,undefined8 *param_3,undefined8 param_4,
             longlong param_5)

{
  longlong *plVar1;
  int *piVar2;
  u_long *puVar3;
  int iVar4;
  int iVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  u_long uVar8;
  u_long uVar9;
  u_long uVar10;
  int iVar11;
  uint uVar12;
  void *pvVar13;
  u_long *puVar14;
  u_long *puVar15;
  undefined8 uVar16;
  longlong lVar17;
  undefined8 *_Buf1;
  longlong lVar18;
  undefined8 *_Buf2;
  ulonglong _Size;
  u_long *puVar19;
  u_long *puVar20;
  longlong *plVar21;
  longlong local_res8;
  undefined8 in_stack_ffffffffffffff28;
  undefined4 uVar22;
  u_long *in_stack_ffffffffffffff48;
  undefined4 uVar23;
  undefined4 uVar24;
  int local_a4;
  u_long *local_a0;
  longlong *plStack_98;
  u_long *local_90;
  longlong *plStack_88;
  u_long *local_80;
  longlong *local_78;
  int local_70;
  longlong local_68;
  undefined8 *local_60;
  longlong local_58;
  longlong local_50;
  undefined8 local_48;
  
  local_48 = 0xfffffffffffffffe;
  if (param_2 == (u_long *)0x0) {
    return 0xe0000001;
  }
  local_a4 = *param_2 * 0x504 + 8;
  if (param_2[0x16122] == 1) {
    local_a4 = *param_2 * 0x504 + 0xc;
    lVar18 = (longlong)(int)param_2[0x16124];
    if (0 < lVar18) {
      puVar20 = param_2 + 0x1616a;
      do {
        local_a4 = local_a4 + 0x108 + *puVar20;
        puVar20 = puVar20 + 0x46;
        lVar18 = lVar18 + -1;
      } while (lVar18 != 0);
    }
  }
  uVar12 = 0;
  uVar24 = 0;
  if (DAT_1802b22a0 == 1) {
    local_a4 = local_a4 + 4;
  }
  local_90 = (u_long *)0x0;
  plStack_88 = (longlong *)0x0;
  pvVar13 = operator_new((longlong)local_a4);
  local_a0 = (u_long *)0x0;
  plStack_98 = (longlong *)0x0;
  FUN_180071f20(&local_a0,pvVar13,(ulonglong)param_2 & 0xff);
  plStack_88 = plStack_98;
  local_90 = local_a0;
  memset(local_a0,0,(longlong)local_a4);
  puVar20 = local_a0;
  if (DAT_1802b22a0 == 1) {
    uVar9 = htonl(local_a4 - 4);
    *puVar20 = uVar9;
    puVar20 = puVar20 + 1;
  }
  uVar9 = htonl(*param_2);
  *puVar20 = uVar9;
  puVar20 = puVar20 + 1;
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
  plVar21 = DAT_1802b2240;
  lVar18 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar18 == 0) {
    if (plVar21 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar21 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar21)(plVar21);
        LOCK();
        piVar2 = (int *)((longlong)plVar21 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar21 + 8))(plVar21);
        }
      }
    }
  }
  else {
    iVar11 = *(int *)(lVar18 + 0x40);
    if (plVar21 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar21 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar21)(plVar21);
        LOCK();
        piVar2 = (int *)((longlong)plVar21 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar21 + 8))(plVar21);
        }
      }
    }
    uVar22 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
    if (iVar11 < 2) {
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
      uVar16 = FUN_180006450(param_4);
      in_stack_ffffffffffffff28 = CONCAT44(uVar22,0xd32);
      FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Totally parameter count: %d",
                    "CControlDelegate::WriteModuleDataToCache",in_stack_ffffffffffffff28,uVar16,
                    *param_2);
    }
  }
  local_res8._0_4_ = 0;
  if (0 < (int)*param_2) {
    puVar19 = param_2 + 1;
    do {
      lVar18 = 2;
      puVar15 = puVar19;
      puVar14 = puVar20;
      do {
        uVar16 = *(undefined8 *)(puVar15 + 2);
        *(undefined8 *)puVar14 = *(undefined8 *)puVar15;
        *(undefined8 *)(puVar14 + 2) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 6);
        *(undefined8 *)(puVar14 + 4) = *(undefined8 *)(puVar15 + 4);
        *(undefined8 *)(puVar14 + 6) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 10);
        *(undefined8 *)(puVar14 + 8) = *(undefined8 *)(puVar15 + 8);
        *(undefined8 *)(puVar14 + 10) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 0xe);
        *(undefined8 *)(puVar14 + 0xc) = *(undefined8 *)(puVar15 + 0xc);
        *(undefined8 *)(puVar14 + 0xe) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 0x12);
        *(undefined8 *)(puVar14 + 0x10) = *(undefined8 *)(puVar15 + 0x10);
        *(undefined8 *)(puVar14 + 0x12) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 0x16);
        *(undefined8 *)(puVar14 + 0x14) = *(undefined8 *)(puVar15 + 0x14);
        *(undefined8 *)(puVar14 + 0x16) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 0x1a);
        *(undefined8 *)(puVar14 + 0x18) = *(undefined8 *)(puVar15 + 0x18);
        *(undefined8 *)(puVar14 + 0x1a) = uVar16;
        puVar3 = puVar14 + 0x20;
        uVar16 = *(undefined8 *)(puVar15 + 0x1e);
        *(undefined8 *)(puVar14 + 0x1c) = *(undefined8 *)(puVar15 + 0x1c);
        *(undefined8 *)(puVar14 + 0x1e) = uVar16;
        puVar15 = puVar15 + 0x20;
        lVar18 = lVar18 + -1;
        puVar14 = puVar3;
      } while (lVar18 != 0);
      *puVar3 = *puVar15;
      puVar15 = puVar19 + 0x41;
      lVar18 = 8;
      puVar14 = puVar20 + 0x41;
      do {
        uVar16 = *(undefined8 *)(puVar15 + 2);
        *(undefined8 *)puVar14 = *(undefined8 *)puVar15;
        *(undefined8 *)(puVar14 + 2) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 6);
        *(undefined8 *)(puVar14 + 4) = *(undefined8 *)(puVar15 + 4);
        *(undefined8 *)(puVar14 + 6) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 10);
        *(undefined8 *)(puVar14 + 8) = *(undefined8 *)(puVar15 + 8);
        *(undefined8 *)(puVar14 + 10) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 0xe);
        *(undefined8 *)(puVar14 + 0xc) = *(undefined8 *)(puVar15 + 0xc);
        *(undefined8 *)(puVar14 + 0xe) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 0x12);
        *(undefined8 *)(puVar14 + 0x10) = *(undefined8 *)(puVar15 + 0x10);
        *(undefined8 *)(puVar14 + 0x12) = uVar16;
        uVar16 = *(undefined8 *)(puVar15 + 0x16);
        *(undefined8 *)(puVar14 + 0x14) = *(undefined8 *)(puVar15 + 0x14);
        *(undefined8 *)(puVar14 + 0x16) = uVar16;
        uVar9 = puVar15[0x19];
        uVar10 = puVar15[0x1a];
        uVar8 = puVar15[0x1b];
        puVar14[0x18] = puVar15[0x18];
        puVar14[0x19] = uVar9;
        puVar14[0x1a] = uVar10;
        puVar14[0x1b] = uVar8;
        uVar16 = *(undefined8 *)(puVar15 + 0x1e);
        *(undefined8 *)(puVar14 + 0x1c) = *(undefined8 *)(puVar15 + 0x1c);
        *(undefined8 *)(puVar14 + 0x1e) = uVar16;
        puVar15 = puVar15 + 0x20;
        lVar18 = lVar18 + -1;
        puVar14 = puVar14 + 0x20;
      } while (lVar18 != 0);
      puVar20 = puVar20 + 0x141;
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
      plVar21 = DAT_1802b2240;
      lVar18 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar18 == 0) {
        if (plVar21 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar21 + 1;
          lVar18 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar18 == 1) {
            (**(code **)*plVar21)(plVar21);
            LOCK();
            piVar2 = (int *)((longlong)plVar21 + 0xc);
            iVar11 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar11 == 1) {
              (**(code **)(*plVar21 + 8))(plVar21);
            }
          }
        }
      }
      else {
        iVar11 = *(int *)(lVar18 + 0x40);
        if (plVar21 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar21 + 1;
          lVar18 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar18 == 1) {
            (**(code **)*plVar21)(plVar21);
            LOCK();
            piVar2 = (int *)((longlong)plVar21 + 0xc);
            iVar4 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar4 == 1) {
              (**(code **)(*plVar21 + 8))(plVar21);
            }
          }
        }
        uVar22 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
        if (iVar11 < 2) {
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
          uVar16 = FUN_180006450(param_4);
          in_stack_ffffffffffffff48 = puVar19 + 0x41;
          in_stack_ffffffffffffff28 = CONCAT44(uVar22,0xd3f);
          FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Write key->value[%d]: %s --> %s",
                        "CControlDelegate::WriteModuleDataToCache",in_stack_ffffffffffffff28,uVar16,
                        (int)local_res8,puVar19,in_stack_ffffffffffffff48);
        }
      }
      local_res8._0_4_ = (int)local_res8 + 1;
      puVar19 = puVar19 + 0x161;
    } while ((int)local_res8 < (int)*param_2);
  }
  uVar9 = htonl(param_2[0x16122]);
  uVar22 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
  *puVar20 = uVar9;
  if (param_2[0x16122] == 1) {
    uVar9 = param_2[0x16124];
    uVar10 = htonl(uVar9);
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
    plVar21 = DAT_1802b2240;
    lVar18 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar18 == 0) {
      if (plVar21 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar21 + 1;
        lVar18 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar18 == 1) {
          (**(code **)*plVar21)(plVar21);
          LOCK();
          piVar2 = (int *)((longlong)plVar21 + 0xc);
          iVar11 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar11 == 1) {
            (**(code **)(*plVar21 + 8))(plVar21);
          }
        }
      }
    }
    else {
      iVar11 = *(int *)(lVar18 + 0x40);
      if (plVar21 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar21 + 1;
        lVar18 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar18 == 1) {
          (**(code **)*plVar21)(plVar21);
          LOCK();
          piVar2 = (int *)((longlong)plVar21 + 0xc);
          iVar4 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar4 == 1) {
            (**(code **)(*plVar21 + 8))(plVar21);
          }
        }
      }
      uVar22 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
      if (iVar11 < 2) {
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
        uVar16 = FUN_180006450(param_4);
        in_stack_ffffffffffffff28 = CONCAT44(uVar22,0xd4d);
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s User custom data, block number=%d",
                      "CControlDelegate::WriteModuleDataToCache",in_stack_ffffffffffffff28,uVar16,
                      uVar9);
      }
    }
    puVar20[1] = uVar10;
    puVar20 = puVar20 + 2;
    iVar11 = 0;
    local_res8 = 0;
    local_58 = (longlong)(int)uVar9;
    if (0 < (int)uVar9) {
      param_2 = param_2 + 0x1616a;
      do {
        puVar19 = param_2 + -0x44;
        lVar18 = 2;
        puVar15 = puVar19;
        puVar14 = puVar20;
        do {
          uVar16 = *(undefined8 *)(puVar15 + 2);
          *(undefined8 *)puVar14 = *(undefined8 *)puVar15;
          *(undefined8 *)(puVar14 + 2) = uVar16;
          uVar16 = *(undefined8 *)(puVar15 + 6);
          *(undefined8 *)(puVar14 + 4) = *(undefined8 *)(puVar15 + 4);
          *(undefined8 *)(puVar14 + 6) = uVar16;
          uVar16 = *(undefined8 *)(puVar15 + 10);
          *(undefined8 *)(puVar14 + 8) = *(undefined8 *)(puVar15 + 8);
          *(undefined8 *)(puVar14 + 10) = uVar16;
          uVar16 = *(undefined8 *)(puVar15 + 0xe);
          *(undefined8 *)(puVar14 + 0xc) = *(undefined8 *)(puVar15 + 0xc);
          *(undefined8 *)(puVar14 + 0xe) = uVar16;
          uVar16 = *(undefined8 *)(puVar15 + 0x12);
          *(undefined8 *)(puVar14 + 0x10) = *(undefined8 *)(puVar15 + 0x10);
          *(undefined8 *)(puVar14 + 0x12) = uVar16;
          uVar16 = *(undefined8 *)(puVar15 + 0x16);
          *(undefined8 *)(puVar14 + 0x14) = *(undefined8 *)(puVar15 + 0x14);
          *(undefined8 *)(puVar14 + 0x16) = uVar16;
          uVar9 = puVar15[0x19];
          uVar10 = puVar15[0x1a];
          uVar8 = puVar15[0x1b];
          puVar14[0x18] = puVar15[0x18];
          puVar14[0x19] = uVar9;
          puVar14[0x1a] = uVar10;
          puVar14[0x1b] = uVar8;
          puVar3 = puVar14 + 0x20;
          uVar9 = puVar15[0x1d];
          uVar10 = puVar15[0x1e];
          uVar8 = puVar15[0x1f];
          puVar14[0x1c] = puVar15[0x1c];
          puVar14[0x1d] = uVar9;
          puVar14[0x1e] = uVar10;
          puVar14[0x1f] = uVar8;
          puVar15 = puVar15 + 0x20;
          lVar18 = lVar18 + -1;
          puVar14 = puVar3;
        } while (lVar18 != 0);
        *puVar3 = *puVar15;
        uVar9 = htonl(*param_2);
        uVar22 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
        uVar23 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
        puVar20[0x41] = uVar9;
        puVar20 = puVar20 + 0x42;
        pvVar13 = *(void **)(param_2 + -2);
        if (pvVar13 == (void *)0x0) {
LAB_180050b66:
          if (*param_2 != 0) {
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
            plVar21 = DAT_1802b2240;
            lVar18 = DAT_1802b2238;
            if (DAT_1802b2240 != (longlong *)0x0) {
              LOCK();
              *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
              UNLOCK();
            }
            if (lVar18 == 0) {
              if (plVar21 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar21 + 1;
                lVar18 = *plVar1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)lVar18 == 1) {
                  (**(code **)*plVar21)(plVar21);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar21 + 0xc);
                  iVar11 = *piVar2;
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (iVar11 == 1) {
                    (**(code **)(*plVar21 + 8))(plVar21);
                  }
                }
              }
            }
            else {
              iVar4 = *(int *)(lVar18 + 0x40);
              if (plVar21 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar21 + 1;
                lVar18 = *plVar1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)lVar18 == 1) {
                  (**(code **)*plVar21)(plVar21);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar21 + 0xc);
                  iVar5 = *piVar2;
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (iVar5 == 1) {
                    (**(code **)(*plVar21 + 8))(plVar21);
                  }
                }
              }
              if (iVar4 < 5) {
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
                uVar16 = FUN_180006450(param_4);
                FUN_180015b40(&DAT_1802b2230,4,
                              "[%s@%d] %s User custom data error, length != 0 but data is null, index=%d, name=%s, length=%d"
                              ,"CControlDelegate::WriteModuleDataToCache",CONCAT44(uVar22,0xd6b),
                              uVar16,iVar11,puVar19,CONCAT44(uVar23,*param_2));
              }
            }
            uVar24 = 0xe0000018;
            break;
          }
        }
        else if ((int)*param_2 < 1) {
          if (pvVar13 == (void *)0x0) goto LAB_180050b66;
        }
        else {
          memcpy(puVar20,pvVar13,(longlong)(int)*param_2);
          puVar20 = (u_long *)((longlong)puVar20 + (longlong)(int)*param_2);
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
        plVar21 = DAT_1802b2240;
        lVar18 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar18 == 0) {
          if (plVar21 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar21 + 1;
            lVar18 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar18 == 1) {
              (**(code **)*plVar21)(plVar21);
              LOCK();
              piVar2 = (int *)((longlong)plVar21 + 0xc);
              iVar4 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar4 == 1) {
                (**(code **)(*plVar21 + 8))(plVar21);
              }
            }
          }
        }
        else {
          iVar4 = *(int *)(lVar18 + 0x40);
          if (plVar21 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar21 + 1;
            lVar18 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar18 == 1) {
              (**(code **)*plVar21)(plVar21);
              LOCK();
              piVar2 = (int *)((longlong)plVar21 + 0xc);
              iVar5 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar5 == 1) {
                (**(code **)(*plVar21 + 8))(plVar21);
              }
            }
          }
          uVar22 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
          uVar23 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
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
            uVar16 = FUN_180006450(param_4);
            in_stack_ffffffffffffff48 = (u_long *)CONCAT44(uVar23,*param_2);
            in_stack_ffffffffffffff28 = CONCAT44(uVar22,0xd72);
            FUN_180015b40(&DAT_1802b2230,1,
                          "[%s@%d] %s User custom data, index=%d, name=%s, length=%d",
                          "CControlDelegate::WriteModuleDataToCache",in_stack_ffffffffffffff28,
                          uVar16,iVar11,puVar19,in_stack_ffffffffffffff48);
          }
        }
        iVar11 = iVar11 + 1;
        local_res8 = local_res8 + 1;
        param_2 = param_2 + 0x46;
      } while (local_res8 < local_58);
    }
  }
  else {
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
    plVar21 = DAT_1802b2240;
    lVar18 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar18 == 0) {
      if (plVar21 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar21 + 1;
        lVar18 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar18 == 1) {
          (**(code **)*plVar21)(plVar21);
          LOCK();
          piVar2 = (int *)((longlong)plVar21 + 0xc);
          iVar11 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar11 == 1) {
            (**(code **)(*plVar21 + 8))(plVar21);
          }
        }
      }
    }
    else {
      iVar11 = *(int *)(lVar18 + 0x40);
      if (plVar21 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar21 + 1;
        lVar18 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar18 == 1) {
          (**(code **)*plVar21)(plVar21);
          LOCK();
          piVar2 = (int *)((longlong)plVar21 + 0xc);
          iVar4 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar4 == 1) {
            (**(code **)(*plVar21 + 8))(plVar21);
          }
        }
      }
      if (iVar11 < 2) {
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
        uVar16 = FUN_180006450(param_4);
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s No user custom data",
                      "CControlDelegate::WriteModuleDataToCache",CONCAT44(uVar22,0xd77),uVar16);
      }
    }
  }
  local_50 = param_5 + 0x18;
  iVar11 = _Mtx_lock();
  if (iVar11 != 0) {
    std::_Throw_C_error(iVar11);
  }
  if (plStack_98 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_98 + 1) = (int)plStack_98[1] + 1;
    UNLOCK();
  }
  local_78 = plStack_98;
  local_80 = local_a0;
  local_70 = local_a4;
  plVar21 = (longlong *)(param_5 + 8);
  lVar18 = FUN_1800202d0(plVar21,param_3);
  if (lVar18 != *plVar21) {
    _Buf2 = (undefined8 *)(lVar18 + 0x20);
    uVar6 = *(ulonglong *)(lVar18 + 0x30);
    if (0xf < *(ulonglong *)(lVar18 + 0x38)) {
      _Buf2 = (undefined8 *)*_Buf2;
    }
    uVar7 = param_3[2];
    _Buf1 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      _Buf1 = (undefined8 *)*param_3;
    }
    _Size = uVar6;
    if (uVar7 < uVar6) {
      _Size = uVar7;
    }
    if (_Size != 0) {
      uVar12 = memcmp(_Buf1,_Buf2,_Size);
    }
    if (uVar12 == 0) {
      if (uVar7 < uVar6) {
        uVar12 = 0xffffffff;
      }
      else {
        uVar12 = (uint)(uVar7 != uVar6);
      }
    }
    if (-1 < (int)uVar12) goto LAB_18005115c;
  }
  local_60 = param_3;
  lVar17 = FUN_1800722b0(plVar21);
  FUN_180072000(plVar21,&local_68,lVar18,lVar17 + 0x20,lVar17);
  lVar18 = local_68;
LAB_18005115c:
  FUN_18001d870(lVar18 + 0x40,&local_80);
  plVar21 = local_78;
  *(int *)(lVar18 + 0x50) = local_70;
  if (local_78 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_78 + 1;
    lVar18 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar18 == 1) {
      (**(code **)*local_78)(local_78);
      LOCK();
      piVar2 = (int *)((longlong)plVar21 + 0xc);
      iVar11 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar11 == 1) {
        (**(code **)(*local_78 + 8))();
      }
    }
  }
  iVar11 = _Mtx_unlock(local_50);
  if (iVar11 != 0) {
    std::_Throw_C_error(iVar11);
  }
  plVar21 = plStack_98;
  if (plStack_98 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_98 + 1;
    lVar18 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar18 == 1) {
      (**(code **)*plStack_98)(plStack_98);
      LOCK();
      piVar2 = (int *)((longlong)plVar21 + 0xc);
      iVar11 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar11 == 1) {
        (**(code **)(*plStack_98 + 8))();
      }
    }
  }
  return uVar24;
}

