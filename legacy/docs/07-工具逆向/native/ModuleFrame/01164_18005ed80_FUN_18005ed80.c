
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8
FUN_18005ed80(undefined8 param_1,longlong param_2,undefined8 param_3,u_long *param_4,
             undefined8 param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  u_long uVar5;
  u_long uVar6;
  longlong *plVar7;
  u_long uVar8;
  u_long uVar9;
  u_long *puVar10;
  u_long *puVar11;
  u_long *puVar12;
  void *_Dst;
  undefined8 uVar13;
  u_long *puVar14;
  longlong lVar15;
  u_long *puVar16;
  int iVar17;
  __uint64 _Size;
  longlong local_res8;
  int local_res18;
  u_long *in_stack_ffffffffffffffa8;
  undefined4 uVar18;
  
  if ((param_2 == 0) || (param_4 == (u_long *)0x0)) {
    uVar13 = 0xe0000001;
  }
  else {
    iVar17 = 0;
    uVar8 = ntohl(*(u_long *)(param_2 + 0x10));
    puVar16 = (u_long *)(param_2 + 0x14);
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
    plVar7 = DAT_1802b2240;
    lVar15 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar15 == 0) {
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar7 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar15 + 0x40);
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar7 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
          }
        }
      }
      if (iVar3 < 3) {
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
        uVar13 = FUN_180006450(param_5);
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Totally parameter count: %d",
                      "CControlDelegate::ImportModuleDataFromMem",0x16c1,uVar13,uVar8);
      }
    }
    *param_4 = uVar8;
    local_res18 = 0;
    local_res8 = 0;
    if (0 < (int)uVar8) {
      puVar12 = param_4 + 1;
      do {
        if (0xff < local_res18) break;
        lVar15 = 2;
        puVar10 = puVar16;
        puVar14 = puVar12;
        do {
          uVar13 = *(undefined8 *)(puVar10 + 2);
          *(undefined8 *)puVar14 = *(undefined8 *)puVar10;
          *(undefined8 *)(puVar14 + 2) = uVar13;
          uVar13 = *(undefined8 *)(puVar10 + 6);
          *(undefined8 *)(puVar14 + 4) = *(undefined8 *)(puVar10 + 4);
          *(undefined8 *)(puVar14 + 6) = uVar13;
          uVar13 = *(undefined8 *)(puVar10 + 10);
          *(undefined8 *)(puVar14 + 8) = *(undefined8 *)(puVar10 + 8);
          *(undefined8 *)(puVar14 + 10) = uVar13;
          uVar13 = *(undefined8 *)(puVar10 + 0xe);
          *(undefined8 *)(puVar14 + 0xc) = *(undefined8 *)(puVar10 + 0xc);
          *(undefined8 *)(puVar14 + 0xe) = uVar13;
          uVar13 = *(undefined8 *)(puVar10 + 0x12);
          *(undefined8 *)(puVar14 + 0x10) = *(undefined8 *)(puVar10 + 0x10);
          *(undefined8 *)(puVar14 + 0x12) = uVar13;
          uVar13 = *(undefined8 *)(puVar10 + 0x16);
          *(undefined8 *)(puVar14 + 0x14) = *(undefined8 *)(puVar10 + 0x14);
          *(undefined8 *)(puVar14 + 0x16) = uVar13;
          uVar13 = *(undefined8 *)(puVar10 + 0x1a);
          *(undefined8 *)(puVar14 + 0x18) = *(undefined8 *)(puVar10 + 0x18);
          *(undefined8 *)(puVar14 + 0x1a) = uVar13;
          puVar11 = puVar14 + 0x20;
          uVar13 = *(undefined8 *)(puVar10 + 0x1e);
          *(undefined8 *)(puVar14 + 0x1c) = *(undefined8 *)(puVar10 + 0x1c);
          *(undefined8 *)(puVar14 + 0x1e) = uVar13;
          puVar10 = puVar10 + 0x20;
          lVar15 = lVar15 + -1;
          puVar14 = puVar11;
        } while (lVar15 != 0);
        *puVar11 = *puVar10;
        puVar10 = puVar12 + 0x41;
        puVar14 = puVar16 + 0x41;
        lVar15 = 8;
        puVar11 = puVar10;
        do {
          uVar13 = *(undefined8 *)(puVar14 + 2);
          *(undefined8 *)puVar11 = *(undefined8 *)puVar14;
          *(undefined8 *)(puVar11 + 2) = uVar13;
          uVar13 = *(undefined8 *)(puVar14 + 6);
          *(undefined8 *)(puVar11 + 4) = *(undefined8 *)(puVar14 + 4);
          *(undefined8 *)(puVar11 + 6) = uVar13;
          uVar13 = *(undefined8 *)(puVar14 + 10);
          *(undefined8 *)(puVar11 + 8) = *(undefined8 *)(puVar14 + 8);
          *(undefined8 *)(puVar11 + 10) = uVar13;
          uVar13 = *(undefined8 *)(puVar14 + 0xe);
          *(undefined8 *)(puVar11 + 0xc) = *(undefined8 *)(puVar14 + 0xc);
          *(undefined8 *)(puVar11 + 0xe) = uVar13;
          uVar13 = *(undefined8 *)(puVar14 + 0x12);
          *(undefined8 *)(puVar11 + 0x10) = *(undefined8 *)(puVar14 + 0x10);
          *(undefined8 *)(puVar11 + 0x12) = uVar13;
          uVar13 = *(undefined8 *)(puVar14 + 0x16);
          *(undefined8 *)(puVar11 + 0x14) = *(undefined8 *)(puVar14 + 0x14);
          *(undefined8 *)(puVar11 + 0x16) = uVar13;
          uVar9 = puVar14[0x19];
          uVar5 = puVar14[0x1a];
          uVar6 = puVar14[0x1b];
          puVar11[0x18] = puVar14[0x18];
          puVar11[0x19] = uVar9;
          puVar11[0x1a] = uVar5;
          puVar11[0x1b] = uVar6;
          uVar13 = *(undefined8 *)(puVar14 + 0x1e);
          *(undefined8 *)(puVar11 + 0x1c) = *(undefined8 *)(puVar14 + 0x1c);
          *(undefined8 *)(puVar11 + 0x1e) = uVar13;
          puVar14 = puVar14 + 0x20;
          lVar15 = lVar15 + -1;
          puVar11 = puVar11 + 0x20;
        } while (lVar15 != 0);
        puVar16 = puVar16 + 0x141;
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
        plVar7 = DAT_1802b2240;
        lVar15 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar15 == 0) {
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            lVar15 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar15 == 1) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              iVar3 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar15 + 0x40);
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            lVar15 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar15 == 1) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              iVar4 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar4 == 1) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
          if (iVar3 < 3) {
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
            uVar13 = FUN_180006450(param_5);
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Read key->value[%d]: %s --> %s",
                          "CControlDelegate::ImportModuleDataFromMem",0x16d0,uVar13,local_res18,
                          puVar12,puVar10);
            in_stack_ffffffffffffffa8 = puVar10;
          }
        }
        local_res18 = local_res18 + 1;
        local_res8 = local_res8 + 1;
        puVar12 = puVar12 + 0x161;
      } while (local_res8 < (int)uVar8);
    }
    uVar8 = ntohl(*puVar16);
    param_4[0x16122] = uVar8;
    if (uVar8 == 1) {
      uVar8 = ntohl(puVar16[1]);
      puVar16 = puVar16 + 2;
      param_4[0x16124] = uVar8;
      for (; (iVar17 < (int)uVar8 && (iVar17 < 0x80)); iVar17 = iVar17 + 1) {
        puVar14 = param_4 + (longlong)iVar17 * 0x46 + 0x16126;
        lVar15 = 2;
        puVar12 = puVar16;
        puVar10 = puVar14;
        do {
          uVar13 = *(undefined8 *)(puVar12 + 2);
          *(undefined8 *)puVar10 = *(undefined8 *)puVar12;
          *(undefined8 *)(puVar10 + 2) = uVar13;
          uVar13 = *(undefined8 *)(puVar12 + 6);
          *(undefined8 *)(puVar10 + 4) = *(undefined8 *)(puVar12 + 4);
          *(undefined8 *)(puVar10 + 6) = uVar13;
          uVar13 = *(undefined8 *)(puVar12 + 10);
          *(undefined8 *)(puVar10 + 8) = *(undefined8 *)(puVar12 + 8);
          *(undefined8 *)(puVar10 + 10) = uVar13;
          uVar13 = *(undefined8 *)(puVar12 + 0xe);
          *(undefined8 *)(puVar10 + 0xc) = *(undefined8 *)(puVar12 + 0xc);
          *(undefined8 *)(puVar10 + 0xe) = uVar13;
          uVar13 = *(undefined8 *)(puVar12 + 0x12);
          *(undefined8 *)(puVar10 + 0x10) = *(undefined8 *)(puVar12 + 0x10);
          *(undefined8 *)(puVar10 + 0x12) = uVar13;
          uVar13 = *(undefined8 *)(puVar12 + 0x16);
          *(undefined8 *)(puVar10 + 0x14) = *(undefined8 *)(puVar12 + 0x14);
          *(undefined8 *)(puVar10 + 0x16) = uVar13;
          uVar9 = puVar12[0x19];
          uVar5 = puVar12[0x1a];
          uVar6 = puVar12[0x1b];
          puVar10[0x18] = puVar12[0x18];
          puVar10[0x19] = uVar9;
          puVar10[0x1a] = uVar5;
          puVar10[0x1b] = uVar6;
          puVar11 = puVar10 + 0x20;
          uVar9 = puVar12[0x1d];
          uVar5 = puVar12[0x1e];
          uVar6 = puVar12[0x1f];
          puVar10[0x1c] = puVar12[0x1c];
          puVar10[0x1d] = uVar9;
          puVar10[0x1e] = uVar5;
          puVar10[0x1f] = uVar6;
          puVar12 = puVar12 + 0x20;
          lVar15 = lVar15 + -1;
          puVar10 = puVar11;
        } while (lVar15 != 0);
        *puVar11 = *puVar12;
        uVar9 = ntohl(puVar16[0x41]);
        _Size = (__uint64)(int)uVar9;
        puVar14[0x44] = uVar9;
        _Dst = operator_new(_Size);
        *(void **)(puVar14 + 0x42) = _Dst;
        memcpy(_Dst,puVar16 + 0x42,_Size);
        puVar16 = (u_long *)((longlong)(puVar16 + 0x42) + _Size);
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
        plVar7 = DAT_1802b2240;
        lVar15 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar15 == 0) {
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            lVar15 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar15 == 1) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              iVar3 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar15 + 0x40);
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            lVar15 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar15 == 1) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              iVar4 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar4 == 1) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
          uVar18 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
          if (iVar3 < 3) {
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
            uVar13 = FUN_180006450(param_5);
            in_stack_ffffffffffffffa8 = (u_long *)CONCAT44(uVar18,uVar9);
            FUN_180015b40(&DAT_1802b2230,2,
                          "[%s@%d] %s User custom data, index=%d, name=%s, length=%d",
                          "CControlDelegate::ImportModuleDataFromMem",0x16ff,uVar13,iVar17,puVar14,
                          in_stack_ffffffffffffffa8);
          }
        }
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
      plVar7 = DAT_1802b2240;
      lVar15 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar15 == 0) {
        if (plVar7 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar7 + 1;
          lVar15 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar15 == 1) {
            (**(code **)*plVar7)(plVar7);
            LOCK();
            piVar2 = (int *)((longlong)plVar7 + 0xc);
            iVar17 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar17 == 1) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
      }
      else {
        iVar17 = *(int *)(lVar15 + 0x40);
        if (plVar7 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar7 + 1;
          lVar15 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar15 == 1) {
            (**(code **)*plVar7)(plVar7);
            LOCK();
            piVar2 = (int *)((longlong)plVar7 + 0xc);
            iVar3 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar3 == 1) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
        if (iVar17 < 3) {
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
          uVar13 = FUN_180006450(param_5);
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s No user custom data",
                        "CControlDelegate::ImportModuleDataFromMem",0x1704,uVar13);
        }
      }
    }
    uVar13 = 0;
  }
  return uVar13;
}

