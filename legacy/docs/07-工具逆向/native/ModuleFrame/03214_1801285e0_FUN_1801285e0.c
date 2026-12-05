
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801285e0(undefined8 param_1,int param_2,char *param_3,undefined1 param_4,
                       undefined4 param_5,undefined8 param_6,undefined1 param_7)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  void *pvVar7;
  ulonglong uVar8;
  char cVar9;
  uint uVar10;
  ulonglong uVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  char *pcVar14;
  int iVar15;
  longlong *plVar16;
  undefined1 auStack_1a8 [32];
  undefined8 local_188;
  char *local_180;
  int local_178;
  undefined8 *local_170;
  int local_168;
  char local_164;
  char local_163;
  undefined1 local_162;
  longlong *local_160;
  undefined8 local_158;
  longlong local_150;
  longlong *local_148;
  longlong local_140;
  longlong *local_138;
  undefined8 local_130;
  undefined1 local_128;
  undefined7 uStack_127;
  undefined8 local_118;
  ulonglong local_110;
  undefined1 local_108;
  undefined7 uStack_107;
  undefined8 local_f8;
  ulonglong local_f0;
  undefined1 local_e8;
  undefined7 uStack_e7;
  undefined8 local_d8;
  ulonglong local_d0;
  void *local_c8 [3];
  ulonglong local_b0;
  void *local_a8 [3];
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_130 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1a8;
  local_162 = param_4;
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  uVar11 = FUN_180058190(&DAT_1802b22d0);
  if ((int)uVar11 != 0) {
    return uVar11;
  }
  if (param_2 != 10999) {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180108f30(&DAT_1802b2890,&local_150,param_2);
    if (local_150 == 0) {
      cVar9 = FUN_18001dbc0(4);
      if (cVar9 != '\0') {
        uVar12 = FUN_18001db50();
        local_180 = (char *)CONCAT44(local_180._4_4_,param_2);
        local_188 = CONCAT44(local_188._4_4_,0xb44);
        FUN_180015b40(uVar12,4,"[%s@%d] Can not find any procedure from the procedure Id %d",
                      "CUserModuleDelegate::RunProcedureById");
      }
      uVar11 = 0xe0000316;
    }
    else {
      local_180 = (char *)CONCAT71(local_180._1_7_,param_7);
      local_188 = param_6;
      uVar10 = FUN_1800dd010(local_150,param_4,param_5,param_3);
      uVar11 = (ulonglong)uVar10;
      if ((uVar10 != 0) && (cVar9 = FUN_18001dbc0(4), cVar9 != '\0')) {
        puVar13 = (undefined8 *)FUN_18008f870(local_88,uVar11);
        pcVar14 = (char *)FUN_1800dcef0(local_150,&local_e8);
        if (0xf < (ulonglong)puVar13[3]) {
          puVar13 = (undefined8 *)*puVar13;
        }
        if (0xf < *(ulonglong *)(pcVar14 + 0x18)) {
          pcVar14 = *(char **)pcVar14;
        }
        uVar12 = FUN_18001db50();
        local_188 = CONCAT44(local_188._4_4_,0xb4b);
        local_180 = pcVar14;
        local_178 = param_2;
        local_170 = puVar13;
        FUN_180015b40(uVar12,4,"[%s@%d] Start to run procedure(%s, %d) failed, error code=%s",
                      "CUserModuleDelegate::RunProcedureById");
        if (0xf < local_d0) {
          operator_delete((void *)CONCAT71(uStack_e7,local_e8));
        }
        local_d0 = 0xf;
        local_d8 = 0;
        local_e8 = 0;
        if (0xf < local_70) {
          operator_delete(local_88[0]);
        }
      }
    }
    plVar16 = local_148;
    if (local_148 == (longlong *)0x0) {
      return uVar11;
    }
    LOCK();
    plVar4 = local_148 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 != 0) {
      return uVar11;
    }
    (**(code **)*local_148)(local_148);
    LOCK();
    piVar1 = (int *)((longlong)plVar16 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 != 0) {
      return uVar11;
    }
    (**(code **)(*local_148 + 8))();
    return uVar11;
  }
  iVar15 = 0;
  local_158 = 0;
  local_160 = (longlong *)FUN_18001f150();
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  uVar10 = FUN_180115740(&DAT_1802b2890,&local_160);
  uVar11 = (ulonglong)uVar10;
  if (uVar10 != 0) goto LAB_180128cdc;
  uVar12 = FUN_18008e6b0();
  FUN_18006d870(uVar12);
  local_164 = '\0';
  pcVar14 = param_3;
  if (0xf < *(ulonglong *)(param_3 + 0x18)) {
    pcVar14 = *(char **)param_3;
  }
  pcVar14 = strstr(pcVar14,"##RunProcedureSilently##");
  if (pcVar14 != (char *)0x0) {
    local_164 = '\x01';
    cVar9 = FUN_18001dbc0(2);
    if (cVar9 != '\0') {
      pcVar14 = param_3;
      if (0xf < *(ulonglong *)(param_3 + 0x18)) {
        pcVar14 = *(char **)param_3;
      }
      uVar12 = FUN_18001db50();
      local_188 = CONCAT44(local_188._4_4_,0xb5e);
      local_180 = pcVar14;
      FUN_180015b40(uVar12,2,"[%s@%d] Start SilentExec %s","CUserModuleDelegate::RunProcedureById");
    }
    pcVar14 = param_3;
    if (0xf < *(ulonglong *)(param_3 + 0x18)) {
      pcVar14 = *(char **)param_3;
    }
    FUN_18008fcb0(0,pcVar14 + 0x18);
  }
  local_163 = '\0';
  local_168 = 0;
  plVar16 = (longlong *)*local_160;
  if (plVar16 == local_160) {
LAB_180128ccd:
    uVar11 = 0xe0000316;
  }
  else {
    do {
      plVar4 = (longlong *)plVar16[3];
      lVar5 = plVar16[2];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
        UNLOCK();
      }
      local_140 = lVar5;
      local_138 = plVar4;
      if (lVar5 == 0) {
        cVar9 = FUN_18001dbc0(4);
        if (cVar9 != '\0') {
          uVar12 = FUN_18001db50();
          local_188 = CONCAT44(local_188._4_4_,0xb69);
          FUN_180015b40(uVar12,4,"[%s@%d] Procedure is null","CUserModuleDelegate::RunProcedureById"
                       );
        }
LAB_180128983:
        iVar15 = local_168;
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar6 = plVar4 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            iVar15 = local_168;
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
              iVar15 = local_168;
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar5 + 0x50);
        if ((iVar3 == 10999) || (iVar3 == 100000)) {
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar6 = plVar4 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            iVar3 = (int)*plVar6;
            UNLOCK();
            goto joined_r0x000180128c94;
          }
        }
        else {
          local_168 = iVar15 + 1;
          if (*(char *)(lVar5 + 0xe8) == '\0') {
            uVar12 = FUN_18008eec0();
            cVar9 = FUN_1800e4370(uVar12,iVar3);
            if (cVar9 == '\0') {
              if (local_164 == '\0') {
                local_180 = (char *)CONCAT71(local_180._1_7_,param_7);
                local_188 = param_6;
                uVar10 = FUN_1800dd010(lVar5,local_162,param_5,param_3);
                uVar11 = (ulonglong)uVar10;
              }
              else {
                local_110 = 0xf;
                local_118 = 0;
                local_128 = 0;
                FUN_180006300(&local_128,"##RunProcedureSilently##",0x18);
                local_180 = (char *)((ulonglong)local_180 & 0xffffffffffffff00);
                local_188 = param_6;
                uVar10 = FUN_1800dd010(lVar5,local_162,param_5,&local_128);
                uVar11 = (ulonglong)uVar10;
                if (0xf < local_110) {
                  operator_delete((void *)CONCAT71(uStack_127,local_128));
                }
              }
              if ((int)uVar11 == 0) {
                local_163 = '\x01';
              }
              else {
                uVar12 = FUN_18008e6b0();
                FUN_18006de20(uVar12);
                cVar9 = FUN_18001dbc0(4);
                if (cVar9 != '\0') {
                  puVar13 = (undefined8 *)FUN_18008f870(local_68,uVar11);
                  pcVar14 = (char *)FUN_1800dcef0(lVar5,&local_108);
                  if (0xf < (ulonglong)puVar13[3]) {
                    puVar13 = (undefined8 *)*puVar13;
                  }
                  if (0xf < *(ulonglong *)(pcVar14 + 0x18)) {
                    pcVar14 = *(char **)pcVar14;
                  }
                  uVar12 = FUN_18001db50();
                  local_178 = 10999;
                  local_188 = CONCAT44(local_188._4_4_,0xb8e);
                  local_180 = pcVar14;
                  local_170 = puVar13;
                  FUN_180015b40(uVar12,4,
                                "[%s@%d] Start to run procedure(%s, %d) failed, error code=%s",
                                "CUserModuleDelegate::RunProcedureById");
                  if (0xf < local_f0) {
                    operator_delete((void *)CONCAT71(uStack_107,local_108));
                  }
                  local_f0 = 0xf;
                  local_f8 = 0;
                  local_108 = 0;
                  if (0xf < local_50) {
                    operator_delete(local_68[0]);
                  }
                }
              }
              goto LAB_180128983;
            }
            cVar9 = FUN_18001dbc0(1);
            if (cVar9 != '\0') {
              pcVar14 = (char *)FUN_1800dcef0(lVar5,local_a8);
              iVar15 = *(int *)(lVar5 + 0x50);
              if (0xf < *(ulonglong *)(pcVar14 + 0x18)) {
                pcVar14 = *(char **)pcVar14;
              }
              uVar12 = FUN_18001db50();
              local_188 = CONCAT44(local_188._4_4_,0xb7e);
              local_180 = pcVar14;
              local_178 = iVar15;
              FUN_180015b40(uVar12,1,
                            "[%s@%d] Procedure(%s, %d) has preceded node, ignore run operation",
                            "CUserModuleDelegate::RunProcedureById");
              pvVar7 = local_a8[0];
              uVar8 = local_90;
              goto joined_r0x000180128afd;
            }
          }
          else {
            cVar9 = FUN_18001dbc0(2);
            if (cVar9 != '\0') {
              pcVar14 = (char *)FUN_1800dcef0(lVar5,local_c8);
              iVar15 = *(int *)(lVar5 + 0x50);
              if (0xf < *(ulonglong *)(pcVar14 + 0x18)) {
                pcVar14 = *(char **)pcVar14;
              }
              uVar12 = FUN_18001db50();
              local_188 = CONCAT44(local_188._4_4_,0xb78);
              local_180 = pcVar14;
              local_178 = iVar15;
              FUN_180015b40(uVar12,2,"[%s@%d] Procedure(%s, %d) is excluded, ignore run operation",
                            "CUserModuleDelegate::RunProcedureById");
              pvVar7 = local_c8[0];
              uVar8 = local_b0;
joined_r0x000180128afd:
              if (0xf < uVar8) {
                operator_delete(pvVar7);
              }
            }
          }
          iVar15 = local_168;
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar6 = plVar4 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            iVar3 = (int)*plVar6;
            UNLOCK();
joined_r0x000180128c94:
            if (iVar3 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              iVar15 = local_168;
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                iVar15 = local_168;
              }
            }
          }
        }
      }
      plVar16 = (longlong *)*plVar16;
    } while (plVar16 != local_160);
    if ((local_163 == '\0') && (0 < iVar15)) {
      uVar11 = 0xe000031d;
    }
    else if (iVar15 == 0) goto LAB_180128ccd;
  }
  if (local_164 != '\0') {
    uVar11 = 0;
  }
LAB_180128cdc:
  plVar16 = (longlong *)*local_160;
  *local_160 = (longlong)local_160;
  local_160[1] = (longlong)local_160;
  if (plVar16 != local_160) {
    do {
      plVar4 = (longlong *)*plVar16;
      plVar6 = (longlong *)plVar16[3];
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar6 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
      operator_delete(plVar16);
      plVar16 = plVar4;
    } while (plVar4 != local_160);
  }
  operator_delete(local_160);
  return uVar11;
}

