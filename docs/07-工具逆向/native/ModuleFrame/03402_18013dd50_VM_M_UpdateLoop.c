
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 VM_M_UpdateLoop(undefined4 param_1,undefined4 *param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong ****pppplVar8;
  int iVar9;
  int iVar10;
  undefined1 auStack_1d8 [32];
  undefined4 local_1b8;
  longlong ***local_1b0;
  undefined1 local_1a8;
  undefined1 local_1a7;
  undefined1 local_1a6;
  undefined1 local_1a5;
  void *local_1a0;
  undefined8 local_198;
  void *local_190;
  undefined8 local_188;
  undefined4 local_178;
  undefined4 local_174;
  undefined4 local_170;
  undefined4 local_16c;
  undefined8 *local_168;
  undefined8 local_160;
  undefined8 *local_158;
  undefined8 local_150;
  undefined8 *local_148;
  undefined8 local_140;
  undefined8 *local_138;
  undefined8 local_130;
  undefined8 *local_128;
  undefined8 local_120;
  undefined8 *local_118;
  undefined8 local_110;
  undefined1 local_108 [8];
  undefined1 local_100 [8];
  undefined1 local_f8 [8];
  undefined1 local_f0 [8];
  undefined1 local_e8 [8];
  undefined1 local_e0 [8];
  undefined1 local_d8 [16];
  undefined1 local_c8 [16];
  undefined1 local_b8 [16];
  undefined1 local_a8 [16];
  longlong ***local_98 [3];
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x13dd50  240  VM_M_UpdateLoop */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  if (param_2 == (undefined4 *)0x0) {
    uVar6 = 0xe0000001;
  }
  else {
    cVar5 = FUN_18001dbc0(2);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_1b0 = (longlong ***)CONCAT44(local_1b0._4_4_,param_1);
      local_1b8 = 0x4bd;
      FUN_180015b40(uVar7,2,"[%s@%d] VM_M_UpdateLoop(loopId=%d)","VM_M_UpdateLoop");
    }
    cVar5 = FUN_18001dbc0(2);
    if (cVar5 != '\0') {
      pppplVar8 = (longlong ****)FUN_180106f70(local_58,param_2);
      if ((longlong ***)0xf < pppplVar8[3]) {
        pppplVar8 = (longlong ****)*pppplVar8;
      }
      uVar7 = FUN_18001db50();
      local_1b8 = 0x4be;
      local_1b0 = (longlong ***)pppplVar8;
      FUN_180015b40(uVar7,2,"[%s@%d] %s","VM_M_UpdateLoop");
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
    iVar10 = 0;
    local_128 = (undefined8 *)0x0;
    local_120 = 0;
    local_128 = (undefined8 *)FUN_180079120(&local_128);
    local_118 = (undefined8 *)0x0;
    local_110 = 0;
    local_118 = (undefined8 *)FUN_180079120(&local_118);
    local_190 = (void *)0x0;
    local_188 = 0;
    local_190 = (void *)FUN_180079120(&local_190);
    local_1a0 = (void *)0x0;
    local_198 = 0;
    local_1a0 = (void *)FUN_180079120(&local_1a0);
    iVar9 = iVar10;
    if (0 < (int)param_2[4]) {
      do {
        local_1b8 = CONCAT31(local_1b8._1_3_,DAT_1802b2205);
        FUN_180071bb0(&local_128,local_d8,0,param_2 + (longlong)iVar9 + 5);
        iVar9 = iVar9 + 1;
      } while (iVar9 < (int)param_2[4]);
    }
    iVar9 = iVar10;
    if (0 < (int)param_2[0x115]) {
      do {
        local_1b8 = CONCAT31(local_1b8._1_3_,DAT_1802b2205);
        FUN_180071bb0(&local_118,local_b8,0,param_2 + (longlong)iVar9 + 0x116);
        iVar9 = iVar9 + 1;
      } while (iVar9 < (int)param_2[0x115]);
    }
    iVar9 = iVar10;
    if (0 < (int)param_2[0x226]) {
      do {
        local_1b8 = CONCAT31(local_1b8._1_3_,DAT_1802b2205);
        FUN_180071bb0(&local_190,local_a8,0,param_2 + (longlong)iVar9 + 0x227);
        iVar9 = iVar9 + 1;
      } while (iVar9 < (int)param_2[0x226]);
    }
    if (0 < (int)param_2[0x337]) {
      do {
        local_1b8 = CONCAT31(local_1b8._1_3_,DAT_1802b2205);
        FUN_180071bb0(&local_1a0,local_c8,0,param_2 + (longlong)iVar10 + 0x338);
        iVar10 = iVar10 + 1;
      } while (iVar10 < (int)param_2[0x337]);
    }
    local_168 = (undefined8 *)0x0;
    local_160 = 0;
    local_168 = (undefined8 *)FUN_180079120(&local_168);
    local_158 = (undefined8 *)0x0;
    local_150 = 0;
    local_158 = (undefined8 *)FUN_180079120(&local_158);
    local_148 = (undefined8 *)0x0;
    local_140 = 0;
    local_148 = (undefined8 *)FUN_180079120(&local_148);
    local_138 = (undefined8 *)0x0;
    local_130 = 0;
    local_138 = (undefined8 *)FUN_180079120(&local_138);
    local_178 = *param_2;
    local_174 = param_2[1];
    local_170 = param_2[2];
    local_16c = param_2[3];
    cVar5 = *(char *)((longlong)local_168[1] + 0x19);
    plVar3 = (longlong *)local_168[1];
    while (cVar5 == '\0') {
      FUN_18003c700(&local_168,plVar3[2]);
      plVar2 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar2;
      cVar5 = *(char *)((longlong)plVar2 + 0x19);
    }
    local_168[1] = local_168;
    *local_168 = local_168;
    local_168[2] = local_168;
    local_160 = 0;
    local_1a6 = 0;
    FUN_180077c20(&local_168,&local_128,0);
    cVar5 = *(char *)((longlong)local_158[1] + 0x19);
    plVar3 = (longlong *)local_158[1];
    while (cVar5 == '\0') {
      FUN_18003c700(&local_158,plVar3[2]);
      plVar2 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar2;
      cVar5 = *(char *)((longlong)plVar2 + 0x19);
    }
    local_158[1] = local_158;
    *local_158 = local_158;
    local_158[2] = local_158;
    local_150 = 0;
    local_1a8 = 0;
    FUN_180077c20(&local_158,&local_118,0);
    cVar5 = *(char *)((longlong)local_148[1] + 0x19);
    plVar3 = (longlong *)local_148[1];
    while (cVar5 == '\0') {
      FUN_18003c700(&local_148,plVar3[2]);
      plVar2 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar2;
      cVar5 = *(char *)((longlong)plVar2 + 0x19);
    }
    local_148[1] = local_148;
    *local_148 = local_148;
    local_148[2] = local_148;
    local_140 = 0;
    local_1a7 = 0;
    FUN_180077c20(&local_148,&local_190,0);
    cVar5 = *(char *)((longlong)local_138[1] + 0x19);
    plVar3 = (longlong *)local_138[1];
    while (cVar5 == '\0') {
      FUN_18003c700(&local_138,plVar3[2]);
      plVar2 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar2;
      cVar5 = *(char *)((longlong)plVar2 + 0x19);
    }
    local_138[1] = local_138;
    *local_138 = local_138;
    local_138[2] = local_138;
    local_130 = 0;
    local_1a5 = 0;
    FUN_180077c20(&local_138,&local_1a0,0);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar6 = FUN_180110690(&DAT_1802b2890,param_1,&local_178);
    FUN_180106620(local_98,&local_178);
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
    plVar3 = DAT_1802b2240;
    lVar4 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar3 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
    else {
      iVar9 = *(int *)(lVar4 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar3 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (iVar9 < 3) {
        pppplVar8 = local_98;
        if (0xf < local_80) {
          pppplVar8 = (longlong ****)local_98[0];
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
        local_1b8 = 0x56b;
        local_1b0 = (longlong ***)pppplVar8;
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s","CControlDelegate::UpdateLoop");
      }
    }
    if (0xf < local_80) {
      operator_delete(local_98[0]);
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
    plVar3 = DAT_1802b2240;
    lVar4 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar3 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
    else {
      iVar9 = *(int *)(lVar4 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar3 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (iVar9 < 3) {
        pppplVar8 = (longlong ****)FUN_18008f870(local_78,uVar6);
        if ((longlong ***)0xf < pppplVar8[3]) {
          pppplVar8 = (longlong ****)*pppplVar8;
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
        local_1b8 = 0x4e6;
        local_1b0 = (longlong ***)pppplVar8;
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] return code: %s","VM_M_UpdateLoop");
        if (0xf < local_60) {
          operator_delete(local_78[0]);
        }
      }
    }
    FUN_18006f0c0(&local_138,local_f8,*local_138,local_138);
    operator_delete(local_138);
    FUN_18006f0c0(&local_148,local_f0,*local_148,local_148);
    operator_delete(local_148);
    FUN_18006f0c0(&local_158,local_108,*local_158,local_158);
    operator_delete(local_158);
    FUN_18006f0c0(&local_168,local_e8,*local_168,local_168);
    operator_delete(local_168);
    cVar5 = *(char *)((longlong)*(longlong **)((longlong)local_1a0 + 8) + 0x19);
    plVar3 = *(longlong **)((longlong)local_1a0 + 8);
    while (cVar5 == '\0') {
      FUN_18003c700(&local_1a0,plVar3[2]);
      plVar2 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar2;
      cVar5 = *(char *)((longlong)plVar2 + 0x19);
    }
    *(void **)((longlong)local_1a0 + 8) = local_1a0;
    *(void **)local_1a0 = local_1a0;
    *(void **)((longlong)local_1a0 + 0x10) = local_1a0;
    local_198 = 0;
    operator_delete(local_1a0);
    cVar5 = *(char *)((longlong)*(longlong **)((longlong)local_190 + 8) + 0x19);
    plVar3 = *(longlong **)((longlong)local_190 + 8);
    while (cVar5 == '\0') {
      FUN_18003c700(&local_190,plVar3[2]);
      plVar2 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar2;
      cVar5 = *(char *)((longlong)plVar2 + 0x19);
    }
    *(void **)((longlong)local_190 + 8) = local_190;
    *(void **)local_190 = local_190;
    *(void **)((longlong)local_190 + 0x10) = local_190;
    local_188 = 0;
    operator_delete(local_190);
    FUN_18006f0c0(&local_118,local_e0,*local_118,local_118);
    operator_delete(local_118);
    FUN_18006f0c0(&local_128,local_100,*local_128,local_128);
    operator_delete(local_128);
  }
  return uVar6;
}

