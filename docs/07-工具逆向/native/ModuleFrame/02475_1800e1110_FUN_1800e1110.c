
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800e1110(longlong param_1,undefined8 param_2,int param_3,int *param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined1 auStack_148 [32];
  undefined4 local_128;
  undefined **local_118;
  code *local_110;
  undefined1 local_108;
  undefined8 local_100;
  undefined **local_f8;
  ulonglong local_f0;
  ulonglong local_e8;
  longlong local_e0;
  undefined8 local_d8;
  int *local_d0;
  longlong local_c8;
  undefined8 local_c0;
  int *local_b8;
  longlong *local_b0;
  longlong *local_a8 [2];
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  ulonglong local_58;
  
  local_100 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  local_f8 = framework::ProcedureConfig::vftable;
  local_f0 = 0;
  local_e0 = 0;
  local_d8 = 0;
  local_d0 = (int *)0x0;
  local_c8 = 0;
  local_c0 = 0;
  local_b8 = (int *)0x0;
  if (DAT_1802b15f0 != 2) {
    local_118 = google::protobuf::internal::FunctionClosure0::vftable;
    local_110 = FUN_18019ddf0;
    local_108 = 0;
    FUN_18016e380(&DAT_1802b15f0,&local_118);
    FUN_180193c30(&local_118);
  }
  local_e8 = 0;
  puVar3 = *(undefined8 **)(param_1 + 0x150);
  local_b0 = DAT_1802b15e8;
  local_a8[0] = DAT_1802b15e8;
  uVar7 = local_d8;
  for (puVar4 = (undefined8 *)*puVar3; local_d8 = uVar7, puVar4 != puVar3;
      puVar4 = (undefined8 *)*puVar4) {
    local_d8._4_4_ = (int)((ulonglong)uVar7 >> 0x20);
    if (local_d0 == (int *)0x0) {
LAB_1800e121d:
      iVar6 = local_d8._4_4_ + 1;
      FUN_1801a3ee0(&local_e0,iVar6);
      uVar7 = local_d8;
LAB_1800e122f:
      local_d8 = uVar7;
      *local_d0 = *local_d0 + 1;
      lVar8 = FUN_180006d70(local_d0,local_e0);
      *(longlong *)(local_d0 + (longlong)(int)local_d8 * 2 + 2) = lVar8;
      local_d8 = CONCAT44(local_d8._4_4_,(int)local_d8 + 1);
    }
    else {
      local_d8._0_4_ = (int)uVar7;
      if (*local_d0 <= (int)local_d8) {
        if (*local_d0 == local_d8._4_4_) goto LAB_1800e121d;
        goto LAB_1800e122f;
      }
      lVar8 = *(longlong *)(local_d0 + (longlong)(int)local_d8 * 2 + 2);
      local_d8 = CONCAT44(local_d8._4_4_,(int)local_d8 + 1);
    }
    *(undefined4 *)(lVar8 + 0x20) = *(undefined4 *)(puVar4 + 2);
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 3;
    plVar9 = *(longlong **)(lVar8 + 0x18);
    if (plVar9 == DAT_1802b15e8) {
      FUN_180001ac0(lVar8 + 0x18);
    }
    else if (plVar9 != puVar4 + 3) {
      FUN_180006470(plVar9,puVar4 + 3,0,0xffffffffffffffff);
    }
    uVar7 = local_d8;
  }
  puVar3 = *(undefined8 **)(param_1 + 0x160);
  puVar4 = (undefined8 *)*puVar3;
  uVar7 = local_c0;
  do {
    local_c0 = uVar7;
    if (puVar4 == puVar3) {
      local_e8 = local_e8 | 4;
      local_80 = 0xf;
      lVar8 = 0;
      local_88 = 0;
      local_98 = 0;
      FUN_180006300(&local_98,*(undefined8 *)(param_1 + 0x210),(longlong)*(int *)(param_1 + 0x220));
      if (local_b0 == DAT_1802b15e8) {
        FUN_180001ac0(&local_b0,&local_98);
      }
      else if (local_b0 != (longlong *)&local_98) {
        FUN_180006470(local_b0,&local_98,0,0xffffffffffffffff);
      }
      if (0xf < local_80) {
        operator_delete((void *)CONCAT71(uStack_97,local_98));
      }
      local_e8 = local_e8 | 8;
      local_60 = 0xf;
      local_68 = 0;
      local_78 = 0;
      FUN_180006300(&local_78,*(undefined8 *)(param_1 + 0x228),(longlong)*(int *)(param_1 + 0x238));
      if (local_a8[0] == DAT_1802b15e8) {
        FUN_180001ac0(local_a8,&local_78);
      }
      else if (local_a8[0] != (longlong *)&local_78) {
        FUN_180006470(local_a8[0],&local_78,0,0xffffffffffffffff);
      }
      if (0xf < local_60) {
        operator_delete((void *)CONCAT71(uStack_77,local_78));
      }
      iVar6 = FUN_180004ea0(&local_f8);
      plVar9 = local_b0;
      *param_4 = iVar6;
      if (param_3 < iVar6) {
        local_f8 = framework::ProcedureConfig::vftable;
        if ((local_b0 != DAT_1802b15e8) && (local_b0 != (longlong *)0x0)) {
          if (0xf < (ulonglong)local_b0[3]) {
            operator_delete((void *)*local_b0);
          }
          plVar9[3] = 0xf;
          plVar9[2] = 0;
          *(undefined1 *)plVar9 = 0;
          operator_delete(plVar9);
        }
        plVar9 = local_a8[0];
        local_b0 = (longlong *)0x0;
        if ((local_a8[0] != DAT_1802b15e8) && (local_a8[0] != (longlong *)0x0)) {
          if (0xf < (ulonglong)local_a8[0][3]) {
            operator_delete((void *)*local_a8[0]);
          }
          plVar9[3] = 0xf;
          plVar9[2] = 0;
          *(undefined1 *)plVar9 = 0;
          operator_delete(plVar9);
        }
        piVar2 = local_b8;
        local_a8[0] = (longlong *)0x0;
        if ((local_b8 != (int *)0x0) && (local_c8 == 0)) {
          iVar6 = *local_b8;
          if (0 < (longlong)iVar6) {
            do {
              puVar3 = *(undefined8 **)(piVar2 + lVar8 * 2 + 2);
              if (puVar3 != (undefined8 *)0x0) {
                (**(code **)*puVar3)(puVar3,1);
              }
              lVar8 = lVar8 + 1;
            } while (lVar8 < iVar6);
          }
          operator_delete__(local_b8);
        }
        piVar2 = local_d0;
        lVar8 = 0;
        local_b8 = (int *)0x0;
        if ((local_d0 != (int *)0x0) && (local_e0 == 0)) {
          iVar6 = *local_d0;
          if (0 < (longlong)iVar6) {
            do {
              puVar3 = *(undefined8 **)(piVar2 + lVar8 * 2 + 2);
              if (puVar3 != (undefined8 *)0x0) {
                (**(code **)*puVar3)(puVar3,1);
              }
              lVar8 = lVar8 + 1;
            } while (lVar8 < iVar6);
          }
          operator_delete__(local_d0);
        }
        local_d0 = (int *)0x0;
        if ((((local_f0 & 1) != 0) &&
            (plVar9 = (longlong *)(local_f0 & 0xfffffffffffffffe), plVar9[1] == 0)) &&
           (plVar9 != (longlong *)0x0)) {
          if (*plVar9 != 0) {
            FUN_1801a50f0(plVar9);
          }
          operator_delete(plVar9);
        }
        uVar7 = 0xe0000012;
      }
      else {
        cVar5 = FUN_1801a4930(&local_f8,param_2,param_3);
        plVar9 = local_b0;
        if (cVar5 == '\0') {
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
          plVar9 = DAT_1802b2240;
          lVar8 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar8 == 0) {
            if (plVar9 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar9 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar9)(plVar9);
                LOCK();
                piVar2 = (int *)((longlong)plVar9 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar9 + 8))(plVar9);
                }
              }
            }
          }
          else {
            iVar6 = *(int *)(lVar8 + 0x40);
            if (plVar9 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar9 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar9)(plVar9);
                LOCK();
                piVar2 = (int *)((longlong)plVar9 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar9 + 8))(plVar9);
                }
              }
            }
            if (iVar6 < 5) {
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
              local_128 = 0x486;
              FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] SerializeToArray failed",
                            "CProcedure::ExportIOData");
            }
          }
          plVar9 = local_b0;
          lVar8 = 0;
          local_f8 = framework::ProcedureConfig::vftable;
          if ((local_b0 != DAT_1802b15e8) && (local_b0 != (longlong *)0x0)) {
            if (0xf < (ulonglong)local_b0[3]) {
              operator_delete((void *)*local_b0);
            }
            plVar9[3] = 0xf;
            plVar9[2] = 0;
            *(undefined1 *)plVar9 = 0;
            operator_delete(plVar9);
          }
          plVar9 = local_a8[0];
          local_b0 = (longlong *)0x0;
          if ((local_a8[0] != DAT_1802b15e8) && (local_a8[0] != (longlong *)0x0)) {
            if (0xf < (ulonglong)local_a8[0][3]) {
              operator_delete((void *)*local_a8[0]);
            }
            plVar9[3] = 0xf;
            plVar9[2] = 0;
            *(undefined1 *)plVar9 = 0;
            operator_delete(plVar9);
          }
          piVar2 = local_b8;
          local_a8[0] = (longlong *)0x0;
          if ((local_b8 != (int *)0x0) && (local_c8 == 0)) {
            iVar6 = *local_b8;
            if (0 < (longlong)iVar6) {
              do {
                puVar3 = *(undefined8 **)(piVar2 + lVar8 * 2 + 2);
                if (puVar3 != (undefined8 *)0x0) {
                  (**(code **)*puVar3)(puVar3,1);
                }
                lVar8 = lVar8 + 1;
              } while (lVar8 < iVar6);
            }
            operator_delete__(local_b8);
          }
          piVar2 = local_d0;
          lVar8 = 0;
          local_b8 = (int *)0x0;
          if ((local_d0 != (int *)0x0) && (local_e0 == 0)) {
            iVar6 = *local_d0;
            if (0 < (longlong)iVar6) {
              do {
                puVar3 = *(undefined8 **)(piVar2 + lVar8 * 2 + 2);
                if (puVar3 != (undefined8 *)0x0) {
                  (**(code **)*puVar3)(puVar3,1);
                }
                lVar8 = lVar8 + 1;
              } while (lVar8 < iVar6);
            }
            operator_delete__(local_d0);
          }
          local_d0 = (int *)0x0;
          if ((((local_f0 & 1) != 0) &&
              (plVar9 = (longlong *)(local_f0 & 0xfffffffffffffffe), plVar9[1] == 0)) &&
             (plVar9 != (longlong *)0x0)) {
            if (*plVar9 != 0) {
              FUN_1801a50f0(plVar9);
            }
            operator_delete(plVar9);
          }
          uVar7 = 0xe0000018;
        }
        else {
          local_f8 = framework::ProcedureConfig::vftable;
          if ((local_b0 != DAT_1802b15e8) && (local_b0 != (longlong *)0x0)) {
            if (0xf < (ulonglong)local_b0[3]) {
              operator_delete((void *)*local_b0);
            }
            plVar9[3] = 0xf;
            plVar9[2] = 0;
            *(undefined1 *)plVar9 = 0;
            operator_delete(plVar9);
          }
          plVar9 = local_a8[0];
          local_b0 = (longlong *)0x0;
          if ((local_a8[0] != DAT_1802b15e8) && (local_a8[0] != (longlong *)0x0)) {
            if (0xf < (ulonglong)local_a8[0][3]) {
              operator_delete((void *)*local_a8[0]);
            }
            plVar9[3] = 0xf;
            plVar9[2] = 0;
            *(undefined1 *)plVar9 = 0;
            operator_delete(plVar9);
          }
          piVar2 = local_b8;
          local_a8[0] = (longlong *)0x0;
          if ((local_b8 != (int *)0x0) && (local_c8 == 0)) {
            iVar6 = *local_b8;
            if (0 < (longlong)iVar6) {
              do {
                puVar3 = *(undefined8 **)(piVar2 + lVar8 * 2 + 2);
                if (puVar3 != (undefined8 *)0x0) {
                  (**(code **)*puVar3)(puVar3,1);
                }
                lVar8 = lVar8 + 1;
              } while (lVar8 < iVar6);
            }
            operator_delete__(local_b8);
          }
          uVar7 = 0;
          local_b8 = (int *)0x0;
          FUN_180006b00(&local_e0);
          FUN_180001b70(&local_f0);
        }
      }
      return uVar7;
    }
    local_c0._4_4_ = (int)((ulonglong)uVar7 >> 0x20);
    if (local_b8 == (int *)0x0) {
LAB_1800e12d9:
      iVar6 = local_c0._4_4_ + 1;
      FUN_1801a3ee0(&local_c8,iVar6);
      uVar7 = local_c0;
LAB_1800e12e9:
      local_c0 = uVar7;
      *local_b8 = *local_b8 + 1;
      lVar8 = FUN_180006d70(local_b8,local_c8);
      *(longlong *)(local_b8 + (longlong)(int)local_c0 * 2 + 2) = lVar8;
      local_c0 = CONCAT44(local_c0._4_4_,(int)local_c0 + 1);
    }
    else {
      local_c0._0_4_ = (int)uVar7;
      if (*local_b8 <= (int)local_c0) {
        if (*local_b8 == local_c0._4_4_) goto LAB_1800e12d9;
        goto LAB_1800e12e9;
      }
      lVar8 = *(longlong *)(local_b8 + (longlong)(int)local_c0 * 2 + 2);
      local_c0 = CONCAT44(local_c0._4_4_,(int)local_c0 + 1);
    }
    *(undefined4 *)(lVar8 + 0x20) = *(undefined4 *)(puVar4 + 2);
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 3;
    plVar9 = *(longlong **)(lVar8 + 0x18);
    if (plVar9 == DAT_1802b15e8) {
      FUN_180001ac0(lVar8 + 0x18);
    }
    else if (plVar9 != puVar4 + 3) {
      FUN_180006470(plVar9,puVar4 + 3,0,0xffffffffffffffff);
    }
    puVar4 = (undefined8 *)*puVar4;
    uVar7 = local_c0;
  } while( true );
}

