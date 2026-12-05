
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800bed40(longlong param_1,int param_2)

{
  char cVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  int iVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong *plVar14;
  undefined1 *puVar15;
  char *pcVar16;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  undefined4 local_d0;
  longlong *local_c8;
  int local_c0;
  int local_b8 [2];
  int *local_b0;
  longlong *plStack_a8;
  longlong local_a0;
  longlong *local_98;
  longlong local_90;
  longlong *local_80;
  undefined8 local_78;
  undefined1 local_70 [8];
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_78 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_b8[0] = param_2;
  do {
    iVar9 = FUN_18009f390(param_1 + 8,param_1 + 0x20);
  } while (iVar9 != -1);
  plVar12 = (longlong *)(param_1 + 0x10);
  local_a0 = param_1 + 0x20;
  local_90 = param_1 + 8;
  FUN_18007db30(plVar12,local_b8);
  local_98 = (longlong *)(param_1 + 0x28);
  FUN_1800c1c90(local_98,local_b8);
  plVar14 = *(longlong **)*plVar12;
  if (plVar14 != (longlong *)*plVar12) {
    do {
      plVar3 = plVar14 + 5;
      plVar11 = *(longlong **)*plVar3;
      if (plVar11 != (longlong *)*plVar3) {
        do {
          piVar2 = (int *)plVar11[9];
          if (*piVar2 == 3) {
            if (((piVar2[1] == 3) && (piVar2[2] == local_b8[0])) || (piVar2[0x23] == local_b8[0])) {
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
              plVar13 = DAT_1802b2240;
              lVar6 = DAT_1802b2238;
              if (DAT_1802b2240 != (longlong *)0x0) {
                LOCK();
                *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                UNLOCK();
              }
              if (lVar6 == 0) {
                if (plVar13 != (longlong *)0x0) {
                  LOCK();
                  plVar7 = plVar13 + 1;
                  *(int *)plVar7 = (int)*plVar7 + -1;
                  UNLOCK();
                  if ((int)*plVar7 == 0) {
                    (**(code **)*plVar13)(plVar13);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar13 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar13 + 8))(plVar13);
                    }
                  }
                }
              }
              else {
                iVar9 = *(int *)(lVar6 + 0x40);
                if (plVar13 != (longlong *)0x0) {
                  LOCK();
                  plVar7 = plVar13 + 1;
                  *(int *)plVar7 = (int)*plVar7 + -1;
                  UNLOCK();
                  if ((int)*plVar7 == 0) {
                    (**(code **)*plVar13)(plVar13);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar13 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar13 + 8))(plVar13);
                    }
                  }
                }
                if (iVar9 < 3) {
                  plVar13 = plVar11 + 4;
                  if (0xf < (ulonglong)plVar11[7]) {
                    plVar13 = (longlong *)*plVar13;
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
                  local_c0 = local_b8[0];
                  local_d0 = (undefined4)plVar14[4];
                  local_d8 = 0x1a3;
                  local_c8 = plVar13;
                  FUN_180015b40(&DAT_1802b2230,2,
                                "[%s@%d] Remove binding relation for module[%d] param[%s] due to remove event of module[%d]"
                                ,"CModuleParamBindingMgr::OnRemoveModuleNode");
                }
              }
              puVar10 = (undefined8 *)FUN_18007e3a0(plVar3,local_70,plVar11);
              plVar11 = (longlong *)*puVar10;
            }
            else if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
              plVar13 = (longlong *)plVar11[2];
              if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
                cVar1 = *(char *)(*plVar13 + 0x19);
                plVar11 = plVar13;
                plVar13 = (longlong *)*plVar13;
                while (cVar1 == '\0') {
                  cVar1 = *(char *)(*plVar13 + 0x19);
                  plVar11 = plVar13;
                  plVar13 = (longlong *)*plVar13;
                }
              }
              else {
                cVar1 = *(char *)(plVar11[1] + 0x19);
                plVar7 = (longlong *)plVar11[1];
                plVar13 = plVar11;
                while ((plVar11 = plVar7, cVar1 == '\0' && (plVar13 == (longlong *)plVar11[2]))) {
                  cVar1 = *(char *)(plVar11[1] + 0x19);
                  plVar7 = (longlong *)plVar11[1];
                  plVar13 = plVar11;
                }
              }
            }
          }
          else if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
            plVar13 = (longlong *)plVar11[2];
            if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
              cVar1 = *(char *)(*plVar13 + 0x19);
              plVar11 = plVar13;
              plVar13 = (longlong *)*plVar13;
              while (cVar1 == '\0') {
                cVar1 = *(char *)(*plVar13 + 0x19);
                plVar11 = plVar13;
                plVar13 = (longlong *)*plVar13;
              }
            }
            else {
              cVar1 = *(char *)(plVar11[1] + 0x19);
              plVar7 = (longlong *)plVar11[1];
              plVar13 = plVar11;
              while ((plVar11 = plVar7, cVar1 == '\0' && (plVar13 == (longlong *)plVar11[2]))) {
                cVar1 = *(char *)(plVar11[1] + 0x19);
                plVar7 = (longlong *)plVar11[1];
                plVar13 = plVar11;
              }
            }
          }
        } while (plVar11 != (longlong *)*plVar3);
      }
      if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar14[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar14 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar14 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar14[1] + 0x19);
          plVar11 = (longlong *)plVar14[1];
          plVar3 = plVar14;
          while ((plVar14 = plVar11, cVar1 == '\0' && (plVar3 == (longlong *)plVar14[2]))) {
            cVar1 = *(char *)(plVar14[1] + 0x19);
            plVar11 = (longlong *)plVar14[1];
            plVar3 = plVar14;
          }
        }
      }
    } while (plVar14 != (longlong *)*plVar12);
  }
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  FUN_180006300(&local_68,&DAT_18021cf35,0);
  local_b0 = (int *)0x0;
  plStack_a8 = (longlong *)0x0;
  puVar10 = (undefined8 *)*local_98;
  puVar4 = (undefined8 *)*puVar10;
  plVar12 = plStack_a8;
  do {
    plStack_a8 = plVar12;
    if (puVar4 == puVar10) {
      if (plVar12 != (longlong *)0x0) {
        LOCK();
        plVar14 = plVar12 + 1;
        *(int *)plVar14 = (int)*plVar14 + -1;
        UNLOCK();
        if ((int)*plVar14 == 0) {
          (**(code **)*plVar12)(plVar12);
          LOCK();
          piVar2 = (int *)((longlong)plVar12 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar12 + 8))(plVar12);
          }
        }
      }
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
      }
      local_50 = 0xf;
      local_58 = 0;
      local_68 = 0;
      iVar9 = _Mtx_unlock(local_a0);
      if (iVar9 != 0) {
        std::_Throw_C_error(iVar9);
      }
      iVar9 = _Mtx_unlock(local_90);
      if (iVar9 != 0) {
        std::_Throw_C_error(iVar9);
      }
      return;
    }
    plVar12 = *(longlong **)puVar4[5];
    if (plVar12 != (longlong *)puVar4[5]) {
      do {
        if ((longlong *)&local_68 != plVar12 + 5) {
          FUN_180006470(&local_68,plVar12 + 5,0,0xffffffffffffffff);
        }
        plVar3 = plStack_a8;
        plVar14 = (longlong *)plVar12[3];
        local_b0 = (int *)plVar12[2];
        if (plVar14 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar14 + 1) = (int)plVar14[1] + 1;
          UNLOCK();
        }
        local_80 = plStack_a8;
        if (plStack_a8 != (longlong *)0x0) {
          LOCK();
          plVar11 = plStack_a8 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            puVar5 = (undefined8 *)*plStack_a8;
            plStack_a8 = plVar14;
            (*(code *)*puVar5)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar14 = plStack_a8;
            if (*piVar2 == 0) {
              (**(code **)(*local_80 + 8))();
              plVar14 = plStack_a8;
            }
          }
        }
        plStack_a8 = plVar14;
        if (*local_b0 == 3) {
          if ((local_b0[1] == 3) && (local_b0[2] == local_b8[0])) {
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
            plVar14 = DAT_1802b2240;
            lVar6 = DAT_1802b2238;
            if (DAT_1802b2240 != (longlong *)0x0) {
              LOCK();
              *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
              UNLOCK();
            }
            if (lVar6 == 0) {
LAB_1800bf348:
              if (plVar14 != (longlong *)0x0) {
                LOCK();
                plVar3 = plVar14 + 1;
                *(int *)plVar3 = (int)*plVar3 + -1;
                UNLOCK();
                if ((int)*plVar3 == 0) {
                  (**(code **)*plVar14)(plVar14);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar14 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar14 + 8))(plVar14);
                  }
                }
              }
            }
            else {
              iVar9 = *(int *)(lVar6 + 0x40);
              if (plVar14 != (longlong *)0x0) {
                LOCK();
                plVar3 = plVar14 + 1;
                *(int *)plVar3 = (int)*plVar3 + -1;
                UNLOCK();
                if ((int)*plVar3 == 0) {
                  (**(code **)*plVar14)(plVar14);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar14 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar14 + 8))(plVar14);
                  }
                }
              }
              if (iVar9 < 3) {
                puVar15 = &local_68;
                if (0xf < local_50) {
                  puVar15 = (undefined1 *)CONCAT71(uStack_67,local_68);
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
                local_d0 = *(undefined4 *)(puVar4 + 4);
                local_d8 = 0x1c2;
                pcVar16 = 
                "[%s@%d] Remove binding relation for module[%d] param[%s] due to remove event of module[%d], varindex used it"
                ;
                local_c8 = (longlong *)puVar15;
LAB_1800bf434:
                local_c0 = local_b8[0];
                FUN_180015b40(&DAT_1802b2230,2,pcVar16,"CModuleParamBindingMgr::OnRemoveModuleNode")
                ;
              }
            }
          }
          else {
            if (local_b0[0x23] != local_b8[0]) goto LAB_1800bf4ba;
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
            plVar14 = DAT_1802b2240;
            lVar6 = DAT_1802b2238;
            if (DAT_1802b2240 != (longlong *)0x0) {
              LOCK();
              *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
              UNLOCK();
            }
            if (lVar6 == 0) goto LAB_1800bf348;
            iVar9 = *(int *)(lVar6 + 0x40);
            if (plVar14 != (longlong *)0x0) {
              LOCK();
              plVar3 = plVar14 + 1;
              *(int *)plVar3 = (int)*plVar3 + -1;
              UNLOCK();
              if ((int)*plVar3 == 0) {
                (**(code **)*plVar14)(plVar14);
                LOCK();
                piVar2 = (int *)((longlong)plVar14 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar14 + 8))(plVar14);
                }
              }
            }
            if (iVar9 < 3) {
              puVar15 = &local_68;
              if (0xf < local_50) {
                puVar15 = (undefined1 *)CONCAT71(uStack_67,local_68);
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
              local_d0 = *(undefined4 *)(puVar4 + 4);
              local_d8 = 0x1c7;
              pcVar16 = 
              "[%s@%d] Remove binding relation for module[%d] param[%s] due to remove event of module[%d], value used it"
              ;
              local_c8 = (longlong *)puVar15;
              goto LAB_1800bf434;
            }
          }
          plVar14 = (longlong *)*plVar12;
          *(longlong **)plVar12[1] = plVar14;
          *(longlong *)(*plVar12 + 8) = plVar12[1];
          puVar4[6] = puVar4[6] + -1;
          if (0xf < (ulonglong)plVar12[8]) {
            operator_delete((void *)plVar12[5]);
          }
          plVar12[8] = 0xf;
          plVar12[7] = 0;
          *(undefined1 *)(plVar12 + 5) = 0;
          plVar3 = (longlong *)plVar12[3];
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar3 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar3 + 8))(plVar3);
              }
            }
          }
          operator_delete(plVar12);
          plVar12 = plVar14;
        }
LAB_1800bf4ba:
        plVar12 = (longlong *)*plVar12;
      } while (plVar12 != (longlong *)puVar4[5]);
    }
    plVar12 = plStack_a8;
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar5 = (undefined8 *)puVar4[2];
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar5 + 0x19);
        puVar4 = puVar5;
        puVar5 = (undefined8 *)*puVar5;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar5 + 0x19);
          puVar4 = puVar5;
          puVar5 = (undefined8 *)*puVar5;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar8 = (undefined8 *)puVar4[1];
        puVar5 = puVar4;
        while ((puVar4 = puVar8, cVar1 == '\0' && (puVar5 == (undefined8 *)puVar4[2]))) {
          cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar8 = (undefined8 *)puVar4[1];
          puVar5 = puVar4;
        }
      }
    }
  } while( true );
}

