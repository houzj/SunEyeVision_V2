
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_1800998e0(longlong param_1,undefined4 param_2,undefined8 *param_3,undefined8 *param_4,
                       int param_5,char param_6)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  longlong *plVar4;
  char cVar5;
  uint uVar6;
  ulonglong uVar7;
  longlong lVar8;
  undefined8 uVar9;
  int iVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  ulonglong uVar13;
  longlong lVar14;
  longlong lVar15;
  undefined4 in_XMM0_Da;
  undefined1 auStack_108 [32];
  undefined4 local_e8;
  undefined4 local_e0;
  undefined8 *local_d8;
  undefined8 local_d0;
  undefined4 local_c8 [2];
  longlong local_c0;
  longlong *local_b8;
  longlong local_b0;
  longlong *local_a8;
  undefined1 local_a0 [16];
  ulonglong local_90;
  undefined8 local_88;
  undefined *local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  ulonglong local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_78 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  lVar15 = (longlong)param_5;
  if (param_5 == 0) {
    uVar7 = 0xe0000001;
  }
  else {
    local_c8[0] = param_2;
    if (param_6 != '\0') {
      lVar8 = FUN_18009aab0(param_1 + 0x18,local_c8);
      lVar8 = FUN_180007510(*(undefined8 *)(lVar8 + 0x18));
      in_XMM0_Da = FUN_18003fca0(lVar8,"string");
      *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 1;
      puVar12 = *(undefined8 **)(lVar8 + 0x18);
      if (puVar12 == DAT_1802b15e8) {
        in_XMM0_Da = FUN_180001ac0(lVar8 + 0x18,param_3);
      }
      else if (puVar12 != param_3) {
        in_XMM0_Da = FUN_180006470(puVar12,param_3,0,0xffffffffffffffff);
      }
      if (0 < param_5) {
        puVar12 = param_4;
        do {
          pcVar3 = (char *)*puVar12;
          uVar9 = FUN_18000de60(lVar8 + 0x28);
          if (*pcVar3 != '\0') {
            lVar14 = -1;
            do {
              lVar14 = lVar14 + 1;
            } while (pcVar3[lVar14] != '\0');
          }
          in_XMM0_Da = FUN_180006300(uVar9,pcVar3);
          puVar12 = puVar12 + 2;
          lVar15 = lVar15 + -1;
        } while (lVar15 != 0);
      }
    }
    uVar6 = FUN_18009a900(in_XMM0_Da,local_c8[0],param_3,3);
    if ((uVar6 != 0) && (cVar5 = FUN_18001dbc0(4), cVar5 != '\0')) {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar9 = FUN_18001db50();
      local_d0 = CONCAT44(local_d0._4_4_,uVar6);
      local_e0 = local_c8[0];
      local_e8 = 0x544;
      local_d8 = param_3;
      FUN_180015b40(uVar9,4,"[%s@%d] ##[Global %d]## int field name[%s] clear fail, return %x",
                    "CGlobalVarBindingHandler::BatchSetGlobalVarString");
    }
    local_80 = &DAT_1802b2208;
    FUN_1801e5810(&DAT_1802b2208);
    uVar13 = 0;
    uVar11 = uVar13;
    uVar7 = (ulonglong)uVar6;
    puVar12 = param_4;
    if (0 < param_5) {
      do {
        pcVar3 = (char *)*puVar12;
        local_58 = 0xf;
        local_70 = 0;
        uVar7 = uVar13;
        if (*pcVar3 != '\0') {
          uVar7 = 0xffffffffffffffff;
          do {
            uVar7 = uVar7 + 1;
          } while (pcVar3[uVar7] != '\0');
        }
        local_60 = uVar13;
        FUN_180006300(&local_70,pcVar3,uVar7);
        if ((DAT_1802b3b48 & 1) == 0) {
          DAT_1802b3b48 = DAT_1802b3b48 | 1;
          FUN_1800c92a0(&DAT_1802b3b50);
          atexit((_func_5014 *)&LAB_180202f20);
        }
        FUN_1800cb190(&DAT_1802b3b50,&local_c0);
        plVar4 = local_b8;
        iVar10 = (int)uVar11;
        if (local_c0 == 0) {
          if (local_b8 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_b8 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_b8)(local_b8);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_b8 + 8))();
              }
            }
          }
          uVar13 = 0xe0000003;
        }
        else {
          FUN_1800f75f0(local_c0,&local_b0);
          plVar4 = local_a8;
          if (local_b0 == 0) {
            if (local_a8 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_a8 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_a8)(local_a8);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
            uVar13 = 0xe0000003;
          }
          else {
            local_88 = 0xf;
            local_a0[0] = 0;
            local_90 = uVar13;
            FUN_180006470(local_a0,&local_70,0,0xffffffffffffffff);
            uVar6 = FUN_18000ffe0(local_b0,uVar11);
            plVar4 = local_a8;
            uVar13 = (ulonglong)uVar6;
            if (local_a8 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_a8 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_a8)(local_a8);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
          }
          plVar4 = local_b8;
          if (local_b8 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_b8 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_b8)(local_b8);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_b8 + 8))();
              }
            }
          }
        }
        if (0xf < local_58) {
          operator_delete((void *)CONCAT71(uStack_6f,local_70));
        }
        uVar7 = uVar13;
        if ((int)uVar13 != 0) {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = 0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            local_d0 = param_4[(longlong)iVar10 * 2];
            local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,iVar10);
            local_e0 = local_c8[0];
            local_e8 = 0x54d;
            FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] [Global %d] set %d string %s fail",
                          "CGlobalVarBindingHandler::BatchSetGlobalVarString");
          }
          break;
        }
        uVar11 = (ulonglong)(iVar10 + 1U);
        puVar12 = puVar12 + 2;
      } while ((int)(iVar10 + 1U) < param_5);
    }
    FUN_1801e5770(&DAT_1802b2208);
  }
  return uVar7;
}

