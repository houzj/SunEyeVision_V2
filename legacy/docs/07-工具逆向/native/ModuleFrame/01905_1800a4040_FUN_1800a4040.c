
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800a4040(undefined8 *param_1,int *param_2)

{
  longlong *plVar1;
  bool bVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 *puVar8;
  void *pvVar9;
  int iVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  int *piVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  char *pcVar16;
  undefined8 *puVar17;
  undefined4 *puVar18;
  undefined4 in_XMM0_Da;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 uVar19;
  undefined1 auStack_1c8 [32];
  undefined4 local_1a8;
  int *local_1a0;
  int *local_198;
  undefined8 *local_190;
  undefined1 local_188;
  int *local_180;
  undefined8 *local_178;
  undefined8 *local_170;
  int local_168;
  longlong *local_160;
  longlong local_158;
  undefined8 *local_150;
  int *local_148;
  longlong *local_140;
  longlong local_138;
  undefined8 local_130;
  longlong *plStack_128;
  undefined8 local_120;
  longlong *plStack_118;
  undefined8 *local_110;
  int *local_108;
  longlong local_100;
  longlong *local_f0;
  longlong *local_e0;
  undefined8 local_d8;
  undefined4 local_d0;
  undefined4 local_cc;
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined4 local_a8;
  undefined4 local_a4;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_d8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  if (param_2 == (int *)0x0) {
    uVar6 = 0xe0000001;
  }
  else {
    iVar10 = 0;
    local_178 = param_1;
    if (0 < *param_2) {
      do {
        piVar13 = param_2 + (longlong)iVar10 * 0x161 + 1;
        iVar5 = FUN_1800a33d0(param_1,piVar13,piVar13 + 0x41,0x400);
        cVar4 = FUN_18001dbc0(2);
        in_XMM0_Da = extraout_XMM0_Da;
        if (cVar4 != '\0') {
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
          local_1a8 = 0x2d9;
          local_1a0 = piVar13;
          local_198 = piVar13 + 0x41;
          in_XMM0_Da = FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Set %s = %s",
                                     "CGroupNode::LoadModuleData");
        }
        if ((iVar5 != 0) &&
           (cVar4 = FUN_18001dbc0(4), in_XMM0_Da = extraout_XMM0_Da_00, cVar4 != '\0')) {
          uVar6 = FUN_18001db50();
          local_1a8 = 0x2dc;
          local_1a0 = piVar13;
          in_XMM0_Da = FUN_180015b40(uVar6,4,"[%s@%d] Error occurred, param name=%s",
                                     "CGroupNode::LoadModuleData");
        }
        iVar10 = iVar10 + 1;
      } while (iVar10 < *param_2);
    }
    local_158 = 0;
    local_160 = (longlong *)FUN_180070420(in_XMM0_Da,0,0);
    local_148 = (int *)0x0;
    local_150 = (undefined8 *)FUN_180070420(extraout_XMM0_Da_01,0,0);
    *(undefined4 *)(param_1 + 0x3a) = 0;
    *(undefined4 *)(param_1 + 0x3d) = 0;
    plVar12 = (longlong *)param_1[0x39];
    param_1[0x39] = 0;
    param_1[0x38] = 0;
    local_e0 = plVar12;
    if (plVar12 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar12 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar12)(plVar12);
        LOCK();
        piVar13 = (int *)((longlong)plVar12 + 0xc);
        *piVar13 = *piVar13 + -1;
        UNLOCK();
        if (*piVar13 == 0) {
          (**(code **)(*local_e0 + 8))();
        }
      }
    }
    puVar8 = param_1 + 0x3b;
    plVar12 = (longlong *)param_1[0x3c];
    param_1[0x3c] = 0;
    *puVar8 = 0;
    local_170 = puVar8;
    local_f0 = plVar12;
    if (plVar12 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar12 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar12)(plVar12);
        LOCK();
        piVar13 = (int *)((longlong)plVar12 + 0xc);
        *piVar13 = *piVar13 + -1;
        UNLOCK();
        if (*piVar13 == 0) {
          (**(code **)(*local_f0 + 8))();
        }
      }
    }
    if (param_2[0x16122] == 1) {
      local_108 = param_2 + 0x16124;
      local_168 = 0;
      if (0 < *local_108) {
        param_2 = param_2 + 0x1616a;
        do {
          puVar14 = (undefined8 *)0x0;
          piVar13 = local_108 + (longlong)local_168 * 0x46 + 2;
          local_180 = param_2;
          iVar10 = _stricmp((char *)piVar13,"InputField");
          if (iVar10 == 0) {
            local_100 = *(longlong *)(param_2 + -2);
            if (local_100 == 0) {
LAB_1800a4a4c:
              cVar4 = FUN_18001dbc0(4);
              if (cVar4 != '\0') {
                uVar6 = FUN_18001db50();
                local_1a8 = 0x2f4;
                pcVar16 = "[%s@%d] Input field data is null";
LAB_1800a4abd:
                FUN_180015b40(uVar6,4,pcVar16,"CGroupNode::LoadModuleData");
              }
              break;
            }
            iVar10 = (int)((ulonglong)(longlong)*param_2 / 0x84);
            local_138 = (longlong)iVar10;
            param_2 = local_180;
            puVar15 = local_178;
            puVar11 = local_110;
            if (0 < iVar10) {
              local_140 = local_160;
              pcVar16 = (char *)(local_100 + 4);
              param_1 = puVar14;
              do {
                plVar12 = local_140;
                lVar7 = 0;
                local_a8 = *(undefined4 *)(pcVar16 + -4);
                local_a4 = 1;
                local_88 = 0xf;
                local_90 = 0;
                local_a0 = 0;
                if (*pcVar16 != '\0') {
                  lVar7 = -1;
                  do {
                    lVar7 = lVar7 + 1;
                  } while (pcVar16[lVar7] != '\0');
                }
                uVar19 = FUN_180006300(&local_a0,pcVar16,lVar7);
                lVar7 = FUN_180072e60(uVar19,local_160,plVar12[1],&local_a8);
                if (local_158 == 0x492492492492491) {
                  std::_Xlength_error("list<T> too long");
                  goto LAB_1800a4a4c;
                }
                local_158 = local_158 + 1;
                plVar12[1] = lVar7;
                **(longlong **)(lVar7 + 8) = lVar7;
                if (0xf < local_88) {
                  operator_delete((void *)CONCAT71(uStack_9f,local_a0));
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
                plVar12 = DAT_1802b2240;
                lVar7 = DAT_1802b2238;
                if (DAT_1802b2240 != (longlong *)0x0) {
                  LOCK();
                  *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                  UNLOCK();
                }
                if (lVar7 == 0) {
                  if (plVar12 != (longlong *)0x0) {
                    LOCK();
                    plVar1 = plVar12 + 1;
                    *(int *)plVar1 = (int)*plVar1 + -1;
                    UNLOCK();
                    if ((int)*plVar1 == 0) {
                      (**(code **)*plVar12)(plVar12);
                      LOCK();
                      piVar13 = (int *)((longlong)plVar12 + 0xc);
                      *piVar13 = *piVar13 + -1;
                      UNLOCK();
                      if (*piVar13 == 0) {
                        (**(code **)(*plVar12 + 8))(plVar12);
                      }
                    }
                  }
                  bVar2 = false;
                }
                else {
                  bVar2 = *(int *)(lVar7 + 0x40) < 3;
                  if (plVar12 != (longlong *)0x0) {
                    LOCK();
                    plVar1 = plVar12 + 1;
                    *(int *)plVar1 = (int)*plVar1 + -1;
                    UNLOCK();
                    if ((int)*plVar1 == 0) {
                      (**(code **)*plVar12)(plVar12);
                      LOCK();
                      piVar13 = (int *)((longlong)plVar12 + 0xc);
                      *piVar13 = *piVar13 + -1;
                      UNLOCK();
                      if (*piVar13 == 0) {
                        (**(code **)(*plVar12 + 8))(plVar12);
                      }
                    }
                  }
                }
                iVar10 = (int)puVar14;
                if (bVar2) {
                  puVar8 = (undefined8 *)FUN_180107710(local_60,*(undefined4 *)(pcVar16 + -4));
                  if (0xf < (ulonglong)puVar8[3]) {
                    puVar8 = (undefined8 *)*puVar8;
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
                  local_198 = (int *)(local_100 + 4 + (longlong)iVar10 * 0x84);
                  local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar10);
                  local_1a8 = 0x2fc;
                  local_190 = puVar8;
                  FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Input[%d]-->(%s : %s)",
                                "CGroupNode::LoadModuleData");
                  if (0xf < local_48) {
                    operator_delete(local_60[0]);
                  }
                }
                puVar14 = (undefined8 *)(ulonglong)(iVar10 + 1);
                param_1 = (undefined8 *)((longlong)param_1 + 1);
                pcVar16 = pcVar16 + 0x84;
                param_2 = local_180;
                puVar15 = local_178;
                puVar8 = local_170;
                puVar11 = local_110;
              } while ((longlong)param_1 < local_138);
            }
          }
          else {
            iVar10 = _stricmp((char *)piVar13,"OutputField");
            puVar3 = local_150;
            puVar15 = param_1;
            if (iVar10 == 0) {
              local_140 = *(longlong **)(param_2 + -2);
              if (local_140 == (longlong *)0x0) {
LAB_1800a4a7e:
                cVar4 = FUN_18001dbc0(4);
                if (cVar4 != '\0') {
                  uVar6 = FUN_18001db50();
                  local_1a8 = 0x304;
LAB_1800a4ab6:
                  pcVar16 = "[%s@%d] Output field data is null";
                  goto LAB_1800a4abd;
                }
                break;
              }
              iVar10 = (int)((ulonglong)(longlong)*param_2 / 0x84);
              local_138 = (longlong)iVar10;
              if (iVar10 < 1) {
                param_2 = local_180;
                puVar8 = param_1 + 0x3b;
                puVar11 = local_110;
              }
              else {
                pcVar16 = (char *)((longlong)local_140 + 4);
                puVar17 = puVar14;
                do {
                  lVar7 = 0;
                  local_d0 = *(undefined4 *)(pcVar16 + -4);
                  local_cc = 1;
                  local_b0 = 0xf;
                  local_b8 = 0;
                  local_c8 = 0;
                  if (*pcVar16 != '\0') {
                    lVar7 = -1;
                    do {
                      lVar7 = lVar7 + 1;
                    } while (pcVar16[lVar7] != '\0');
                  }
                  uVar19 = FUN_180006300(&local_c8,pcVar16,lVar7);
                  lVar7 = FUN_180072e60(uVar19,puVar3,puVar3[1],&local_d0);
                  if (local_148 == (int *)0x492492492492491) {
                    std::_Xlength_error("list<T> too long");
                    param_1 = puVar3;
                    goto LAB_1800a4a7e;
                  }
                  local_148 = (int *)((longlong)local_148 + 1);
                  puVar3[1] = lVar7;
                  **(longlong **)(lVar7 + 8) = lVar7;
                  if (0xf < local_b0) {
                    operator_delete((void *)CONCAT71(uStack_c7,local_c8));
                  }
                  cVar4 = FUN_18001dbc0(2);
                  iVar10 = (int)puVar17;
                  if (cVar4 != '\0') {
                    puVar8 = (undefined8 *)FUN_180107710(local_80,*(undefined4 *)(pcVar16 + -4));
                    if (0xf < (ulonglong)puVar8[3]) {
                      puVar8 = (undefined8 *)*puVar8;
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
                    local_198 = (int *)((longlong)local_140 + (longlong)iVar10 * 0x84 + 4);
                    local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar10);
                    local_1a8 = 0x30c;
                    local_190 = puVar8;
                    FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Output[%d]-->(%s : %s)",
                                  "CGroupNode::LoadModuleData");
                    if (0xf < local_68) {
                      operator_delete(local_80[0]);
                    }
                  }
                  puVar17 = (undefined8 *)(ulonglong)(iVar10 + 1);
                  puVar14 = (undefined8 *)((longlong)puVar14 + 1);
                  pcVar16 = pcVar16 + 0x84;
                  param_2 = local_180;
                  puVar15 = local_178;
                  puVar8 = local_170;
                  puVar11 = local_110;
                } while ((longlong)puVar14 < local_138);
              }
            }
            else {
              iVar10 = _stricmp((char *)piVar13,"DynamicInData");
              if (iVar10 == 0) {
                iVar10 = *param_2;
                puVar11 = local_110;
                if (0 < iVar10) {
                  *(int *)(param_1 + 0x3a) = iVar10;
                  pvVar9 = operator_new((longlong)iVar10);
                  local_130 = 0;
                  plStack_128 = (longlong *)0x0;
                  FUN_180071f20(&local_130,pvVar9,local_188);
                  FUN_18001d870(param_1 + 0x38,&local_130);
                  plVar12 = plStack_128;
                  if (plStack_128 != (longlong *)0x0) {
                    LOCK();
                    plVar1 = plStack_128 + 1;
                    *(int *)plVar1 = (int)*plVar1 + -1;
                    UNLOCK();
                    if ((int)*plVar1 == 0) {
                      (**(code **)*plStack_128)(plStack_128);
                      LOCK();
                      piVar13 = (int *)((longlong)plVar12 + 0xc);
                      *piVar13 = *piVar13 + -1;
                      UNLOCK();
                      if (*piVar13 == 0) {
                        (**(code **)(*plStack_128 + 8))();
                      }
                    }
                  }
                  memcpy((void *)param_1[0x38],*(void **)(param_2 + -2),(longlong)iVar10);
                  puVar11 = local_110;
                }
              }
              else {
                iVar10 = _stricmp((char *)piVar13,"DynamicOutData");
                if (iVar10 == 0) {
                  iVar10 = *param_2;
                  puVar11 = local_110;
                  if (0 < iVar10) {
                    *(int *)(param_1 + 0x3d) = iVar10;
                    pvVar9 = operator_new((longlong)iVar10);
                    local_120 = 0;
                    plStack_118 = (longlong *)0x0;
                    FUN_180071f20(&local_120,pvVar9,local_188);
                    FUN_18001d870(puVar8,&local_120);
                    plVar12 = plStack_118;
                    if (plStack_118 != (longlong *)0x0) {
                      LOCK();
                      plVar1 = plStack_118 + 1;
                      *(int *)plVar1 = (int)*plVar1 + -1;
                      UNLOCK();
                      if ((int)*plVar1 == 0) {
                        (**(code **)*plStack_118)(plStack_118);
                        LOCK();
                        piVar13 = (int *)((longlong)plVar12 + 0xc);
                        *piVar13 = *piVar13 + -1;
                        UNLOCK();
                        if (*piVar13 == 0) {
                          (**(code **)(*plStack_118 + 8))();
                        }
                      }
                    }
                    memcpy((void *)*puVar8,*(void **)(param_2 + -2),(longlong)iVar10);
                    puVar11 = local_110;
                  }
                }
                else {
                  iVar10 = _stricmp((char *)piVar13,"OutputFieldStatus");
                  piVar13 = local_148;
                  puVar11 = local_110;
                  if (iVar10 == 0) {
                    puVar18 = *(undefined4 **)(param_2 + -2);
                    if (puVar18 == (undefined4 *)0x0) {
                      cVar4 = FUN_18001dbc0(4);
                      if (cVar4 != '\0') {
                        uVar6 = FUN_18001db50();
                        local_1a8 = 0x328;
                        goto LAB_1800a4ab6;
                      }
                      break;
                    }
                    iVar10 = (int)((ulonglong)(longlong)*param_2 >> 2);
                    if ((int *)(longlong)iVar10 == local_148) {
                      puVar11 = (undefined8 *)*local_150;
                      iVar5 = 0;
                      param_2 = local_180;
                      puVar15 = local_178;
                      puVar8 = local_170;
                      local_110 = puVar11;
                      if (0 < iVar10) {
                        do {
                          *(undefined4 *)((longlong)puVar11 + 0x14) = *puVar18;
                          cVar4 = FUN_18001dbc0(2);
                          if (cVar4 != '\0') {
                            plVar12 = puVar11 + 3;
                            if (0xf < (ulonglong)puVar11[6]) {
                              plVar12 = (longlong *)*plVar12;
                            }
                            uVar6 = FUN_18001db50();
                            local_190 = (undefined8 *)CONCAT44(local_190._4_4_,*puVar18);
                            local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar5);
                            local_1a8 = 0x337;
                            local_198 = (int *)plVar12;
                            FUN_180015b40(uVar6,2,"[%s@%d] Input[%d]-->(%s : %d)",
                                          "CGroupNode::LoadModuleData");
                          }
                          puVar11 = (undefined8 *)*puVar11;
                          iVar5 = iVar5 + 1;
                          puVar18 = puVar18 + 1;
                          param_2 = local_180;
                          puVar15 = local_178;
                          puVar8 = local_170;
                        } while (iVar5 < iVar10);
                      }
                    }
                    else {
                      cVar4 = FUN_18001dbc0(4);
                      puVar15 = local_178;
                      puVar8 = local_170;
                      puVar11 = local_110;
                      if (cVar4 != '\0') {
                        uVar6 = FUN_18001db50();
                        puVar15 = local_178;
                        local_190 = (undefined8 *)CONCAT44(local_190._4_4_,iVar10);
                        local_198 = piVar13;
                        local_1a0 = (int *)CONCAT44(local_1a0._4_4_,
                                                    *(undefined4 *)((longlong)local_178 + 0x2c));
                        local_1a8 = 0x32f;
                        FUN_180015b40(uVar6,4,
                                      "[%s@%d] Group[%d] output io size is %d, status size is %d",
                                      "CGroupNode::LoadModuleData");
                        puVar8 = puVar15 + 0x3b;
                        puVar11 = local_110;
                      }
                    }
                  }
                }
              }
            }
          }
          local_110 = puVar11;
          local_168 = local_168 + 1;
          param_2 = param_2 + 0x46;
          param_1 = puVar15;
          local_180 = param_2;
        } while (local_168 < *local_108);
      }
    }
    FUN_1800a2380(param_1,&local_160,&local_150);
    puVar14 = local_150;
    puVar8 = (undefined8 *)*local_150;
    *local_150 = local_150;
    local_150[1] = local_150;
    while (puVar8 != puVar14) {
      puVar15 = (undefined8 *)*puVar8;
      if (0xf < (ulonglong)puVar8[6]) {
        operator_delete((void *)puVar8[3]);
      }
      puVar8[6] = 0xf;
      puVar8[5] = 0;
      *(undefined1 *)(puVar8 + 3) = 0;
      operator_delete(puVar8);
      puVar8 = puVar15;
    }
    operator_delete(puVar14);
    plVar12 = (longlong *)*local_160;
    *local_160 = (longlong)local_160;
    local_160[1] = (longlong)local_160;
    if (plVar12 != local_160) {
      do {
        plVar1 = (longlong *)*plVar12;
        if (0xf < (ulonglong)plVar12[6]) {
          operator_delete((void *)plVar12[3]);
        }
        plVar12[6] = 0xf;
        plVar12[5] = 0;
        *(undefined1 *)(plVar12 + 3) = 0;
        operator_delete(plVar12);
        plVar12 = plVar1;
      } while (plVar1 != local_160);
    }
    operator_delete(local_160);
    uVar6 = 0;
  }
  return uVar6;
}

