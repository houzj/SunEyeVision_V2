
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_1800b8950(longlong param_1)

{
  int *piVar1;
  byte bVar2;
  undefined4 uVar3;
  double dVar4;
  double dVar5;
  double dVar6;
  undefined8 *puVar7;
  char cVar8;
  int iVar9;
  uint uVar10;
  BOOL BVar11;
  int iVar12;
  undefined8 uVar13;
  longlong *plVar14;
  _IMAGE_RUNTIME_FUNCTION_ENTRY *p_Var15;
  longlong *plVar16;
  undefined4 uVar17;
  int iVar18;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined8 **ppuVar19;
  double dVar20;
  float fVar21;
  float fVar22;
  float fVar23;
  undefined1 auStack_1c8 [32];
  undefined8 **local_1a8;
  double local_1a0;
  longlong *local_198;
  longlong *local_190;
  double local_188;
  undefined8 *local_180;
  double local_178;
  char local_168;
  char local_167;
  char local_166;
  undefined4 local_164;
  float *local_160;
  longlong *local_158;
  undefined8 *local_150;
  longlong *plStack_148;
  longlong local_140;
  longlong *local_138;
  LARGE_INTEGER local_130;
  LARGE_INTEGER local_128;
  LARGE_INTEGER local_120;
  longlong local_118;
  LARGE_INTEGER local_110;
  undefined8 local_108;
  undefined4 local_100;
  undefined1 local_fc;
  undefined2 local_fb;
  undefined1 local_f9;
  undefined8 local_f8;
  undefined4 local_f0;
  undefined1 local_ec;
  undefined2 local_eb;
  undefined1 local_e9;
  undefined8 local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  ulonglong local_80;
  
  local_108 = 0xfffffffffffffffe;
  local_80 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  local_118 = param_1 + 0x138;
  iVar9 = _Mtx_lock();
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  if ((*(char *)(param_1 + 0x82) == '\0') || (*(char *)(param_1 + 0x83) == '\0')) {
    cVar8 = FUN_18001dbc0(1);
    if (cVar8 != '\0') {
      plVar14 = (longlong *)(param_1 + 0xa8);
      if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
        plVar14 = (longlong *)*plVar14;
      }
      plVar16 = (longlong *)(param_1 + 0x88);
      if (0xf < *(ulonglong *)(param_1 + 0xa0)) {
        plVar16 = (longlong *)*plVar16;
      }
      uVar13 = FUN_18001db50();
      local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
      local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x31);
      local_198 = plVar16;
      local_190 = plVar14;
      FUN_180015b40(uVar13,1,"[%s@%d] ##[Module %d]##, [name=%s, displayname=%s] is disabled",
                    "CModuleNode::DoWork");
    }
    if (*(char *)(param_1 + 0x83) == '\0') {
      uVar17 = 6;
    }
    else {
      cVar8 = FUN_18001e5c0(param_1);
      uVar17 = 2;
      if (cVar8 != '\0') {
        uVar17 = 4;
      }
    }
    FUN_18001e4e0(param_1,0);
    *(undefined1 *)(param_1 + 0x81) = 0;
    *(undefined4 *)(param_1 + 0x84) = uVar17;
    goto LAB_1800b92d3;
  }
  uVar17 = *(undefined4 *)(param_1 + 0x28);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_140,uVar17);
  if ((local_140 == 0) || (*(char *)(local_140 + 0x14c) == '\0')) {
LAB_1800b8a4f:
    if (*(char *)(param_1 + 0x130) == '\0') {
      *(undefined1 *)(param_1 + 0x130) = 1;
      cVar8 = FUN_18001dbc0(1);
      if (cVar8 != '\0') {
        plVar14 = (longlong *)(param_1 + 0xa8);
        if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
          plVar14 = (longlong *)*plVar14;
        }
        plVar16 = (longlong *)(param_1 + 0x88);
        if (0xf < *(ulonglong *)(param_1 + 0xa0)) {
          plVar16 = (longlong *)*plVar16;
        }
        bVar2 = *(byte *)(param_1 + 0x78);
        uVar13 = FUN_18001db50();
        local_188 = (double)CONCAT44(local_188._4_4_,(uint)bVar2);
        local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
        local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x4d);
        local_198 = plVar16;
        local_190 = plVar14;
        FUN_180015b40(uVar13,1,
                      "[%s@%d] ##[Module %d]##, [name=%s, displayname=%s, forceProcess=%d], start",
                      "CModuleNode::DoWork");
      }
      FUN_1800b99f0(param_1,&local_168);
      uVar17 = 3;
      ppuVar19 = (undefined8 **)FUN_18008f940();
      dVar20 = 0.0;
      iVar18 = -0x1fffff01;
      iVar9 = -0x1fffff01;
      local_100 = *(undefined4 *)(param_1 + 0x2c);
      local_ec = 0;
      local_eb = 0;
      local_e9 = 0;
      local_f8 = *(undefined8 *)(param_1 + 0xf8);
      local_fc = 0;
      local_fb = 0;
      local_f9 = 0;
      local_f0 = local_100;
      local_e8 = local_f8;
      cVar8 = FUN_18001e5c0(param_1);
      dVar4 = dVar20;
      if (cVar8 == '\0') {
        uVar10 = *(uint *)(param_1 + 0x58) >> 1;
        if (((uVar10 & 1) != 0) && (*(char *)(param_1 + 0x78) != '\0')) goto LAB_1800b8cc0;
        if ((*(uint *)(param_1 + 0x58) >> 2 & 1) == 0) {
          if ((uVar10 & 1) == 0) {
            cVar8 = FUN_18001dbc0(4);
            dVar5 = 0.0;
            if (cVar8 != '\0') {
              uVar13 = FUN_18001db50();
              local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
              local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0xa3);
              FUN_180015b40(uVar13,4,"[%s@%d] Unknown execute type, module id=%d",
                            "CModuleNode::DoWork");
              dVar5 = 0.0;
            }
          }
          else {
            VM_M_SetInt(&local_100,"ModuStatus",0,0);
            uVar17 = 1;
            cVar8 = FUN_18001dbc0();
            dVar5 = 0.0;
            if (cVar8 != '\0') {
              uVar13 = FUN_18001db50();
              local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
              local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x9e);
              FUN_180015b40(uVar13,1,"[%s@%d] #Execute type is exception ignore, module id=%d",
                            "CModuleNode::DoWork");
              dVar5 = 0.0;
            }
          }
        }
        else {
          uVar17 = 2;
          cVar8 = FUN_18001dbc0();
          dVar5 = 0.0;
          if (cVar8 != '\0') {
            uVar13 = FUN_18001db50();
            local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
            local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x95);
            FUN_180015b40(uVar13,1,"[%s@%d] #Execute type is branch ignore, module id=%d",
                          "CModuleNode::DoWork");
            dVar5 = 0.0;
          }
        }
      }
      else {
LAB_1800b8cc0:
        BVar11 = QueryPerformanceFrequency(&local_128);
        dVar6 = DAT_18023a738;
        dVar5 = 0.0;
        if ((BVar11 != 0) &&
           (BVar11 = QueryPerformanceCounter(&local_120), dVar5 = 0.0, BVar11 != 0)) {
          dVar5 = ((double)local_120.QuadPart / (double)local_128.QuadPart) * dVar6;
        }
        if (DAT_1802b229e == '\0') {
          plVar14 = *(longlong **)(param_1 + 0x128);
          if (plVar14 == (longlong *)0x0) {
            cVar8 = FUN_18001dbc0(4);
            if (cVar8 != '\0') {
              uVar13 = FUN_18001db50();
              local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x66);
              FUN_180015b40(uVar13,4,"[%s@%d] m_pUserModuleImpl is null","CModuleNode::DoWork");
            }
            goto LAB_1800b9043;
          }
          iVar9 = (**(code **)(*plVar14 + 8))(plVar14,&local_f0,&local_100);
        }
        else {
          local_150 = (undefined8 *)0x0;
          plStack_148 = (longlong *)0x0;
          if ((DAT_1802b4158 & 1) == 0) {
            DAT_1802b4158 = DAT_1802b4158 | 1;
            FUN_1800e88e0();
            atexit(thunk_FUN_18008ef40);
          }
          local_1a8 = &local_150;
          iVar12 = FUN_1800fe080(&DAT_1802b41d8,*(undefined4 *)(param_1 + 0x2c),
                                 *(undefined8 *)(param_1 + 0xf8),param_1 + 0x88);
          puVar7 = local_150;
          if (iVar12 == 0) {
            iVar9 = (**(code **)(*(longlong *)*local_150 + 8))
                              ((longlong *)*local_150,&local_f0,&local_100);
            *(undefined1 *)(puVar7 + 10) = 1;
          }
          else {
            cVar8 = FUN_18001dbc0(4);
            iVar9 = iVar18;
            if (cVar8 != '\0') {
              plVar14 = (longlong *)FUN_18008f870(local_e0,iVar12);
              if (0xf < (ulonglong)plVar14[3]) {
                plVar14 = (longlong *)*plVar14;
              }
              uVar13 = FUN_18001db50();
              local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
              local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x77);
              local_198 = plVar14;
              FUN_180015b40(uVar13,4,
                            "[%s@%d] Get user module impl failed, module id=%d, error code=%s",
                            "CModuleNode::DoWork");
              if (0xf < local_c8) {
                operator_delete(local_e0[0]);
              }
            }
          }
          plVar14 = plStack_148;
          if (plStack_148 != (longlong *)0x0) {
            LOCK();
            plVar16 = plStack_148 + 1;
            *(int *)plVar16 = (int)*plVar16 + -1;
            UNLOCK();
            if ((int)*plVar16 == 0) {
              (**(code **)*plStack_148)(plStack_148);
              LOCK();
              piVar1 = (int *)((longlong)plVar14 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_148 + 8))();
              }
            }
          }
        }
        uVar3 = 0;
        if (iVar9 != 0) {
          cVar8 = FUN_18001dbc0(4);
          if (cVar8 != '\0') {
            uVar13 = FUN_18001db50();
            local_198 = (longlong *)CONCAT44(local_198._4_4_,iVar9);
            local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
            local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x81);
            FUN_180015b40(uVar13,4,"[%s@%d] module process failed,module id=%d, nProcessRstCode[%d]"
                          ,"CModuleNode::DoWork");
          }
          VM_M_SetInt(&local_100,"ModuStatus",0,0);
          uVar3 = uVar17;
        }
        uVar17 = uVar3;
        BVar11 = QueryPerformanceFrequency(&local_110);
        dVar4 = 0.0;
        if ((BVar11 != 0) &&
           (BVar11 = QueryPerformanceCounter(&local_130), dVar4 = dVar20, BVar11 != 0)) {
          dVar4 = ((double)local_130.QuadPart / (double)local_110.QuadPart) * dVar6;
        }
        if (local_167 == '\0') {
          local_164 = 0;
          if (local_168 == '\0') {
            VM_M_BatchSetInt(&local_100,"ModuInLoop",&local_164,0);
          }
          else {
            VM_M_SetInt(&local_100,"ModuInLoop",0);
          }
        }
        else {
          VM_M_SetInt(&local_100,"ModuInLoop",0,(local_166 != '\0') + '\x01');
        }
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        if (*(int *)(param_1 + 0x28) == 100000) {
          DAT_1802b29e0 = DAT_1802b29e0 & iVar9 == 0;
        }
        else {
          p_Var15 = (_IMAGE_RUNTIME_FUNCTION_ENTRY *)
                    ((longlong)&_IMAGE_RUNTIME_FUNCTION_ENTRY_1802bd5bc +
                    (longlong)*(int *)(param_1 + 0x28) * -4);
          p_Var15->BeginAddress = p_Var15->BeginAddress & (uint)(iVar9 == 0);
        }
        cVar8 = FUN_18001dbc0(0);
        if (cVar8 != '\0') {
          local_180 = (undefined8 *)FUN_18001ead0(extraout_XMM0_Da,local_c0,uVar17);
          if (0xf < (ulonglong)local_180[3]) {
            local_180 = (undefined8 *)*local_180;
          }
          plVar14 = (longlong *)(param_1 + 0x88);
          if (0xf < *(ulonglong *)(param_1 + 0xa0)) {
            plVar14 = (longlong *)*plVar14;
          }
          uVar13 = FUN_18001db50();
          local_188 = (double)CONCAT44(local_188._4_4_,uVar17);
          local_190 = (longlong *)CONCAT44(local_190._4_4_,iVar9);
          local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
          local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x8d);
          local_198 = plVar14;
          FUN_180015b40(uVar13,0,
                        "[%s@%d] Call user process, module id=%d, module name=%s, process return code=%d, status code=%d(%s)"
                        ,"CModuleNode::DoWork");
          if (0xf < local_a8) {
            operator_delete(local_c0[0]);
          }
        }
      }
LAB_1800b9043:
      *(int *)(param_1 + 0x7c) = iVar9;
      *(undefined1 *)(param_1 + 0x130) = 0;
      *(undefined4 *)(param_1 + 0x84) = uVar17;
      dVar20 = (double)FUN_18008f940();
      fVar22 = (float)(dVar20 - (double)ppuVar19);
      fVar23 = (float)(dVar4 - dVar5);
      VM_M_SetFloat(&local_100,"ModuRunTime",0,fVar22);
      if (iVar9 == 0) {
        uVar13 = FUN_18008edc0();
        FUN_180093c40(uVar13,*(undefined4 *)(param_1 + 0x2c));
      }
      uVar13 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
      local_1a8 = ppuVar19;
      local_1a0 = dVar20;
      FUN_1800ca230(uVar13,*(undefined4 *)(param_1 + 0x2c),fVar22,fVar23);
      uVar13 = FUN_18008ee40();
      FUN_1800835d0(uVar13,*(undefined4 *)(param_1 + 0x2c),fVar22,fVar23);
      fVar21 = 0.0;
      uVar3 = *(undefined4 *)(param_1 + 0x2c);
      uVar13 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
      FUN_1800cb200(uVar13,&local_160,uVar3);
      plVar14 = local_158;
      if (local_160 != (float *)0x0) {
        fVar21 = *local_160;
      }
      if (local_158 != (longlong *)0x0) {
        LOCK();
        plVar16 = local_158 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)*plVar16 == 0) {
          (**(code **)*local_158)(local_158);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_158 + 8))();
          }
        }
      }
      FUN_18001e4e0(param_1,0);
      *(undefined1 *)(param_1 + 0x81) = 0;
      cVar8 = FUN_18001dbc0(2);
      if (cVar8 != '\0') {
        plVar14 = (longlong *)FUN_18001ead0(extraout_XMM0_Da_00,local_a0,uVar17);
        if (0xf < (ulonglong)plVar14[3]) {
          plVar14 = (longlong *)*plVar14;
        }
        uVar13 = FUN_18001db50();
        local_198 = (longlong *)CONCAT44(local_198._4_4_,uVar17);
        local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
        local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0xc3);
        local_190 = plVar14;
        local_188 = (double)fVar22;
        local_180 = (undefined8 *)(double)fVar23;
        local_178 = (double)fVar21;
        FUN_180015b40(uVar13,2,
                      "[%s@%d] ##[Module %d]##, status=%d(%s), module time=%.3fms, process time=%.3fms, algorithm time=%.3fms"
                      ,"CModuleNode::DoWork");
        if (0xf < local_88) {
          operator_delete(local_a0[0]);
        }
      }
    }
    else {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        plVar14 = (longlong *)(param_1 + 0xa8);
        if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
          plVar14 = (longlong *)*plVar14;
        }
        plVar16 = (longlong *)(param_1 + 0x88);
        if (0xf < *(ulonglong *)(param_1 + 0xa0)) {
          plVar16 = (longlong *)*plVar16;
        }
        uVar13 = FUN_18001db50();
        local_1a0 = (double)CONCAT44(local_1a0._4_4_,*(undefined4 *)(param_1 + 0x2c));
        local_1a8 = (undefined8 **)CONCAT44(local_1a8._4_4_,0x47);
        local_198 = plVar16;
        local_190 = plVar14;
        FUN_180015b40(uVar13,4,
                      "[%s@%d] ##[Module %d]##, [name=%s, displayname=%s] is busy, execute failed",
                      "CModuleNode::DoWork");
      }
      uVar17 = 3;
    }
  }
  else {
    plVar14 = (longlong *)(param_1 + 0x88);
    if (0xf < *(ulonglong *)(param_1 + 0xa0)) {
      plVar14 = (longlong *)*plVar14;
    }
    cVar8 = FUN_18008fcb0(plVar14,0);
    if (cVar8 == '\0') goto LAB_1800b8a4f;
    uVar17 = 0;
  }
  plVar14 = local_138;
  if (local_138 != (longlong *)0x0) {
    LOCK();
    plVar16 = local_138 + 1;
    *(int *)plVar16 = (int)*plVar16 + -1;
    UNLOCK();
    if ((int)*plVar16 == 0) {
      (**(code **)*local_138)(local_138);
      LOCK();
      piVar1 = (int *)((longlong)plVar14 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_138 + 8))();
      }
    }
  }
LAB_1800b92d3:
  iVar9 = _Mtx_unlock(local_118);
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  return uVar17;
}

