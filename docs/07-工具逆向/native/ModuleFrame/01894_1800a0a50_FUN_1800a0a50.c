
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800a0ee3) */
/* WARNING: Removing unreachable block (ram,0x0001800a0ee9) */
/* WARNING: Removing unreachable block (ram,0x0001800a0efe) */
/* WARNING: Removing unreachable block (ram,0x0001800a177c) */
/* WARNING: Removing unreachable block (ram,0x0001800a1782) */
/* WARNING: Removing unreachable block (ram,0x0001800a1790) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 FUN_1800a0a50(longlong param_1)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  longlong *plVar4;
  bool bVar5;
  double dVar6;
  double dVar7;
  double dVar8;
  double dVar9;
  double dVar10;
  bool bVar11;
  longlong lVar12;
  double dVar13;
  char cVar14;
  int iVar15;
  BOOL BVar16;
  uint uVar17;
  int iVar18;
  undefined8 uVar19;
  undefined ***pppuVar20;
  undefined8 *puVar21;
  byte bVar22;
  longlong *plVar23;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar24;
  undefined4 extraout_XMM0_Da_01;
  float fVar25;
  undefined1 auStack_378 [32];
  double local_358;
  double local_350;
  undefined ***local_348;
  undefined8 *local_340;
  undefined4 local_338;
  undefined8 *local_330;
  int local_328;
  undefined8 local_320;
  double local_318;
  int local_310;
  char local_308;
  undefined4 local_304;
  int local_300;
  int local_2fc;
  undefined4 local_2f8;
  int local_2f4;
  undefined8 local_2f0;
  longlong *plStack_2e8;
  longlong *local_2e0;
  undefined8 local_2d8;
  longlong local_2d0;
  longlong *local_2c8;
  longlong *local_2c0;
  longlong *plStack_2b8;
  undefined4 local_2b0;
  undefined8 local_2a8;
  longlong *plStack_2a0;
  longlong local_298;
  longlong lStack_290;
  LARGE_INTEGER local_288;
  LARGE_INTEGER local_280;
  LARGE_INTEGER local_278;
  longlong local_270;
  LARGE_INTEGER local_268;
  LARGE_INTEGER local_260;
  LARGE_INTEGER local_258;
  LARGE_INTEGER local_250;
  LARGE_INTEGER local_248;
  LARGE_INTEGER local_240;
  LARGE_INTEGER local_238;
  LARGE_INTEGER local_230;
  LARGE_INTEGER local_228;
  LARGE_INTEGER local_220;
  LARGE_INTEGER local_218;
  LARGE_INTEGER local_210;
  LARGE_INTEGER local_208;
  LARGE_INTEGER local_200;
  LARGE_INTEGER local_1f8;
  LARGE_INTEGER local_1f0;
  LARGE_INTEGER local_1e8;
  LARGE_INTEGER local_1e0;
  LARGE_INTEGER local_1d8;
  LARGE_INTEGER local_1d0;
  LARGE_INTEGER local_1c8 [2];
  undefined8 local_1b8;
  undefined8 local_1b0;
  undefined1 local_1a8 [8];
  longlong *local_1a0;
  undefined4 local_198;
  undefined1 local_194;
  undefined2 local_193;
  undefined1 local_191;
  undefined8 local_190;
  undefined **local_188;
  undefined8 local_180;
  undefined4 local_178;
  undefined4 local_174;
  undefined4 local_170;
  undefined4 local_16c;
  undefined8 local_168;
  undefined8 uStack_160;
  undefined8 local_158;
  undefined8 local_150;
  undefined8 local_148;
  undefined8 local_140;
  undefined8 local_138;
  undefined4 local_130;
  void *local_128 [3];
  ulonglong local_110;
  void *local_108 [3];
  ulonglong local_f0;
  void *local_e8 [3];
  ulonglong local_d0;
  void *local_c8 [3];
  ulonglong local_b0;
  ulonglong local_a8;
  
  local_1b0 = 0xfffffffffffffffe;
  local_a8 = DAT_1802a6230 ^ (ulonglong)auStack_378;
  local_270 = param_1 + 0x1b0;
  iVar15 = _Mtx_lock();
  if (iVar15 != 0) {
    std::_Throw_C_error(iVar15);
  }
  cVar14 = FUN_18001dbc0(1);
  if (cVar14 != '\0') {
    pppuVar20 = (undefined ***)(param_1 + 0xa8);
    if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
      pppuVar20 = (undefined ***)*pppuVar20;
    }
    bVar22 = *(byte *)(param_1 + 0x78);
    uVar19 = FUN_18001db50();
    local_340 = (undefined8 *)CONCAT44(local_340._4_4_,(uint)bVar22);
    local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
    local_358 = (double)CONCAT44(local_358._4_4_,0x3b);
    local_348 = pppuVar20;
    FUN_180015b40(uVar19,1,"[%s@%d] ##[Group %d]##, [name=%s, forceProcess=%d], start",
                  "CGroupNode::DoWork");
  }
  if (*(char *)(param_1 + 0x82) == '\0') {
    cVar14 = FUN_18001dbc0(1);
    if (cVar14 != '\0') {
      pppuVar20 = (undefined ***)(param_1 + 0xa8);
      if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
        pppuVar20 = (undefined ***)*pppuVar20;
      }
      uVar19 = FUN_18001db50();
      local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
      local_358 = (double)CONCAT44(local_358._4_4_,0x3e);
      local_348 = pppuVar20;
      FUN_180015b40(uVar19,1,"[%s@%d] ##[Group %d]##, [name=%s] is disabled","CGroupNode::DoWork");
    }
    cVar14 = FUN_18001e5c0(param_1);
    iVar15 = 2;
    if (cVar14 != '\0') {
      iVar15 = 4;
    }
    FUN_18001e4e0(param_1,0);
    *(undefined1 *)(param_1 + 0x81) = 0;
    *(int *)(param_1 + 0x84) = iVar15;
    goto LAB_1800a22b9;
  }
  *(undefined1 *)(param_1 + 0x1b8) = 1;
  *(undefined4 *)(param_1 + 0x21c) = 0;
  *(undefined8 *)(param_1 + 0x220) = 1;
  *(undefined4 *)(param_1 + 0x22c) = 0;
  local_304 = 3;
  BVar16 = QueryPerformanceFrequency(&local_210);
  dVar13 = DAT_18023a738;
  uVar24 = extraout_XMM0_Da;
  dVar10 = 0.0;
  if ((BVar16 != 0) &&
     (BVar16 = QueryPerformanceCounter(&local_1f8), uVar24 = extraout_XMM0_Da_00, dVar10 = 0.0,
     BVar16 != 0)) {
    uVar24 = SUB84((double)local_210.QuadPart,0);
    dVar10 = ((double)local_1f8.QuadPart / (double)local_210.QuadPart) * dVar13;
  }
  dVar8 = 0.0;
  dVar9 = 0.0;
  local_2d8 = 0;
  local_2e0 = (longlong *)FUN_1800a8d20(uVar24,0,0);
  local_2fc = 0;
  iVar15 = 0;
  cVar14 = FUN_18001e5c0(param_1);
  if (cVar14 == '\0') {
    uVar17 = *(uint *)(param_1 + 0x58) >> 1;
    if (((uVar17 & 1) != 0) && (*(char *)(param_1 + 0x78) != '\0')) goto LAB_1800a0d63;
    iVar18 = iVar15;
    if ((*(uint *)(param_1 + 0x58) >> 2 & 1) == 0) {
      if ((uVar17 & 1) != 0) {
        cVar14 = FUN_18001dbc0();
        uVar24 = 1;
        dVar8 = 0.0;
        if (cVar14 != '\0') {
          uVar19 = FUN_18001db50();
          local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
          local_358 = (double)CONCAT44(local_358._4_4_,0xf0);
          FUN_180015b40(uVar19,1,"[%s@%d] #Execute type is exception ignore, group id=%d",
                        "CGroupNode::DoWork");
          dVar8 = 0.0;
        }
        goto LAB_1800a2030;
      }
      cVar14 = FUN_18001dbc0(4);
      iVar18 = 0;
      if (cVar14 != '\0') {
        uVar19 = FUN_18001db50();
        local_358 = (double)CONCAT44(local_358._4_4_,0xf5);
        FUN_180015b40(uVar19,4,"[%s@%d] Unknown execute type","CGroupNode::DoWork");
        iVar18 = 0;
      }
LAB_1800a202a:
      uVar24 = 3;
    }
    else {
      cVar14 = FUN_18001dbc0();
      uVar24 = 2;
      iVar18 = 0;
      dVar8 = 0.0;
      if (cVar14 != '\0') {
        uVar19 = FUN_18001db50();
        local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
        local_358 = (double)CONCAT44(local_358._4_4_,0xeb);
        FUN_180015b40(uVar19,1,"[%s@%d] #Execute type is branch ignore, group id=%d",
                      "CGroupNode::DoWork");
        iVar18 = iVar15;
        dVar8 = 0.0;
      }
    }
LAB_1800a2030:
    bVar11 = false;
  }
  else {
LAB_1800a0d63:
    if (*(char *)(param_1 + 0x230) == '\0') {
      cVar14 = FUN_18001dbc0(1);
      if (cVar14 != '\0') {
        uVar19 = FUN_18001db50();
        local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
        local_358 = (double)CONCAT44(local_358._4_4_,100);
        FUN_180015b40(uVar19,1,"[%s@%d] ##[Group %d]## loop is disabled","CGroupNode::DoWork");
      }
    }
    else {
      iVar18 = FUN_1800a5570(param_1);
      if (iVar18 != 0) {
        cVar14 = FUN_18001dbc0(4);
        if (cVar14 != '\0') {
          pppuVar20 = (undefined ***)FUN_18008f870(local_c8,iVar18);
          if ((undefined **)0xf < pppuVar20[3]) {
            pppuVar20 = (undefined ***)*pppuVar20;
          }
          uVar19 = FUN_18001db50();
          local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
          local_358 = (double)CONCAT44(local_358._4_4_,0x5e);
          local_348 = pppuVar20;
          FUN_180015b40(uVar19,4,"[%s@%d] Get loop range failed, group id=%d, error code=%s",
                        "CGroupNode::DoWork");
          if (0xf < local_b0) {
            operator_delete(local_c8[0]);
          }
        }
        goto LAB_1800a202a;
      }
    }
    cVar14 = FUN_18001dbc0(1);
    if (cVar14 != '\0') {
      uVar19 = FUN_18001db50();
      local_338 = *(undefined4 *)(param_1 + 0x228);
      local_340 = (undefined8 *)CONCAT44(local_340._4_4_,*(undefined4 *)(param_1 + 0x220));
      local_348 = (undefined ***)CONCAT44(local_348._4_4_,*(undefined4 *)(param_1 + 0x21c));
      local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
      local_358 = (double)CONCAT44(local_358._4_4_,0x67);
      FUN_180015b40(uVar19,1,"[%s@%d] ##[Group %d] loop ##, [start=%d, stop=%d, interval=%d]",
                    "CGroupNode::DoWork");
    }
    plVar23 = *(longlong **)(param_1 + 0x160);
    local_2c0 = *(longlong **)(param_1 + 0x158);
    if (plVar23 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar23 + 1) = (int)plVar23[1] + 1;
      UNLOCK();
      LOCK();
      *(int *)(plVar23 + 1) = (int)plVar23[1] + 1;
      UNLOCK();
    }
    local_1b8 = 0;
    local_2b0 = 1;
    plStack_2b8 = plVar23;
    if (plVar23 != (longlong *)0x0) {
      LOCK();
      plVar4 = plVar23 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      if ((int)*plVar4 == 0) {
        (**(code **)*plVar23)(plVar23);
        LOCK();
        piVar1 = (int *)((longlong)plVar23 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar23 + 8))(plVar23);
        }
      }
    }
    if (*(int *)(param_1 + 0x21c) < *(int *)(param_1 + 0x220)) {
      local_2f4 = *(int *)(param_1 + 0x234);
    }
    else {
      local_2f4 = -*(int *)(param_1 + 0x234);
    }
    cVar14 = FUN_18001dbc0(1);
    if (cVar14 != '\0') {
      uVar19 = FUN_18001db50();
      local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
      local_358 = (double)CONCAT44(local_358._4_4_,0x6e);
      FUN_180015b40(uVar19,1,"[%s@%d] ##[Group %d]##, process input","CGroupNode::DoWork");
    }
    iVar18 = FUN_1800a4bd0(param_1);
    if ((iVar18 != 0) && (cVar14 = FUN_18001dbc0(4), cVar14 != '\0')) {
      pppuVar20 = (undefined ***)FUN_18008f870(local_128,iVar18);
      if ((undefined **)0xf < pppuVar20[3]) {
        pppuVar20 = (undefined ***)*pppuVar20;
      }
      uVar19 = FUN_18001db50();
      local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
      local_358 = (double)CONCAT44(local_358._4_4_,0x72);
      local_348 = pppuVar20;
      FUN_180015b40(uVar19,4,"[%s@%d] ##[Group %d]## prepare input failed, return %s",
                    "CGroupNode::DoWork");
      if (0xf < local_110) {
        operator_delete(local_128[0]);
      }
    }
    BVar16 = QueryPerformanceFrequency(&local_1f0);
    dVar8 = 0.0;
    if ((BVar16 != 0) && (BVar16 = QueryPerformanceCounter(&local_200), dVar8 = 0.0, BVar16 != 0)) {
      dVar8 = ((double)local_200.QuadPart / (double)local_1f0.QuadPart) * dVar13;
    }
    FUN_1800a7690(param_1,param_1 + 0x180,&local_2e0);
    cVar14 = FUN_18001dbc0(1);
    if (cVar14 != '\0') {
      BVar16 = QueryPerformanceFrequency(&local_1d0);
      dVar6 = 0.0;
      if ((BVar16 != 0) && (BVar16 = QueryPerformanceCounter(&local_1e0), dVar6 = 0.0, BVar16 != 0))
      {
        dVar6 = ((double)local_1e0.QuadPart / (double)local_1d0.QuadPart) * dVar13;
      }
      uVar19 = FUN_18001db50();
      local_358 = (double)CONCAT44(local_358._4_4_,0x7d);
      local_350 = dVar6 - dVar8;
      FUN_180015b40(uVar19,1,"[%s@%d] Group prepare output subscribe used time[%lf]",
                    "CGroupNode::DoWork");
    }
    bVar5 = false;
    local_308 = '\0';
    for (plVar23 = (longlong *)*local_2e0; plVar23 != local_2e0; plVar23 = (longlong *)*plVar23) {
      if (plVar23[0xf] != 0) {
        bVar5 = true;
        local_308 = '\x01';
        break;
      }
    }
    BVar16 = QueryPerformanceFrequency(&local_278);
    dVar8 = 0.0;
    if ((BVar16 != 0) && (BVar16 = QueryPerformanceCounter(&local_258), dVar8 = 0.0, BVar16 != 0)) {
      dVar8 = ((double)local_258.QuadPart / (double)local_278.QuadPart) * dVar13;
    }
    local_188 = vm::ModuleResult::vftable;
    local_180 = 0;
    local_150 = 0;
    local_148 = 0;
    local_140 = 0;
    local_174 = 0;
    local_170 = 1;
    local_16c = 1;
    local_168 = 0;
    uStack_160 = 0;
    local_158 = 0;
    local_138 = 0;
    local_130 = 0;
    local_178 = 0;
    local_2f0 = 0;
    plStack_2e8 = (longlong *)0x0;
    if (bVar5) {
      uVar19 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
      puVar21 = (undefined8 *)FUN_1800cb190(uVar19,local_1a8,*(undefined4 *)(param_1 + 0x2c));
      local_2a8 = 0;
      plStack_2a0 = (longlong *)0x0;
      if (&local_2a8 != puVar21) {
        plStack_2a0 = (longlong *)puVar21[1];
        puVar21[1] = 0;
        local_2a8 = *puVar21;
        *puVar21 = 0;
      }
      local_2f0 = local_2a8;
      plStack_2e8 = plStack_2a0;
      if (local_1a0 != (longlong *)0x0) {
        LOCK();
        plVar23 = local_1a0 + 1;
        *(int *)plVar23 = (int)*plVar23 + -1;
        UNLOCK();
        if ((int)*plVar23 == 0) {
          (**(code **)*local_1a0)(local_1a0);
          LOCK();
          piVar1 = (int *)((longlong)local_1a0 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_1a0 + 8))(local_1a0);
          }
        }
      }
      FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
      local_358 = (double)(param_1 + 0xa8);
      local_348 = &local_188;
      local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0xf0));
      iVar18 = FUN_1800cbec0(local_358,*(undefined4 *)(param_1 + 0x28),
                             *(undefined4 *)(param_1 + 0x2c),param_1 + 0x88);
      if ((iVar18 != 0) && (cVar14 = FUN_18001dbc0(3), cVar14 != '\0')) {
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
        local_358 = (double)CONCAT44(local_358._4_4_,0x95);
        FUN_180015b40(&DAT_1802b2230,3,"[%s@%d] Build pointset pb fail","CGroupNode::DoWork");
      }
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
    lVar12 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar12 == 0) {
      if (plVar23 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar23 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar23)(plVar23);
          LOCK();
          piVar1 = (int *)((longlong)plVar23 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar23 + 8))(plVar23);
          }
        }
      }
    }
    else {
      iVar15 = *(int *)(lVar12 + 0x40);
      if (plVar23 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar23 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar23)(plVar23);
          LOCK();
          piVar1 = (int *)((longlong)plVar23 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar23 + 8))(plVar23);
          }
        }
      }
      if (iVar15 < 2) {
        BVar16 = QueryPerformanceFrequency(&local_268);
        dVar6 = 0.0;
        if ((BVar16 != 0) &&
           (BVar16 = QueryPerformanceCounter(&local_240), dVar6 = 0.0, BVar16 != 0)) {
          dVar6 = ((double)local_240.QuadPart / (double)local_268.QuadPart) * dVar13;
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
        local_350 = dVar6 - dVar8;
        local_358 = (double)CONCAT44(local_358._4_4_,0x98);
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] ToProtobufPointsetBase used time[%lf]",
                      "CGroupNode::DoWork");
      }
    }
    bVar22 = *(byte *)(param_1 + 0x230);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180110bb0(&DAT_1802b2890,&local_2d0,*(undefined4 *)(param_1 + 0x2c));
    if (local_2d0 != 0) {
      bVar22 = bVar22 | *(byte *)(local_2d0 + 0x260);
    }
    *(byte *)(param_1 + 0x260) = bVar22;
    bVar5 = false;
    local_2f8 = 0;
    iVar15 = *(int *)(param_1 + 0x21c);
    dVar8 = 0.0;
    local_300 = iVar15;
    if (iVar15 < *(int *)(param_1 + 0x220)) {
      do {
        local_2fc = local_2fc + 1;
        local_2f8 = 0;
        *(int *)(param_1 + 0x224) = iVar15;
        local_300 = iVar15;
        BVar16 = QueryPerformanceFrequency(&local_220);
        dVar8 = 0.0;
        if ((BVar16 != 0) &&
           (BVar16 = QueryPerformanceCounter(&local_230), dVar8 = 0.0, BVar16 != 0)) {
          dVar8 = ((double)local_230.QuadPart / (double)local_220.QuadPart) * dVar13;
        }
        FUN_1800a7360(param_1,*(undefined4 *)(param_1 + 0x21c),*(undefined4 *)(param_1 + 0x220),
                      iVar15);
        cVar14 = FUN_1800a5780(param_1);
        if (cVar14 != '\0') {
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
          lVar12 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar12 == 0) {
            if (plVar23 != (longlong *)0x0) {
              LOCK();
              plVar4 = plVar23 + 1;
              lVar12 = *plVar4;
              *(int *)plVar4 = (int)*plVar4 + -1;
              UNLOCK();
              if ((int)lVar12 == 1) {
                (**(code **)*plVar23)(plVar23);
                LOCK();
                piVar1 = (int *)((longlong)plVar23 + 0xc);
                iVar15 = *piVar1;
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (iVar15 == 1) {
                  (**(code **)(*plVar23 + 8))(plVar23);
                }
              }
            }
          }
          else {
            iVar2 = *(int *)(lVar12 + 0x40);
            if (plVar23 != (longlong *)0x0) {
              LOCK();
              plVar4 = plVar23 + 1;
              lVar12 = *plVar4;
              *(int *)plVar4 = (int)*plVar4 + -1;
              UNLOCK();
              if ((int)lVar12 == 1) {
                (**(code **)*plVar23)(plVar23);
                LOCK();
                piVar1 = (int *)((longlong)plVar23 + 0xc);
                iVar3 = *piVar1;
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (iVar3 == 1) {
                  (**(code **)(*plVar23 + 8))(plVar23);
                }
              }
            }
            if (iVar2 < 2) {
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
              local_348 = (undefined ***)CONCAT44(local_348._4_4_,iVar15);
              local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
              local_358 = (double)CONCAT44(local_358._4_4_,0xb0);
              FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] ##[Group %d]## loop break, currentIndex=%d",
                            "CGroupNode::DoWork");
            }
          }
          bVar5 = true;
          dVar8 = dVar9;
          goto LAB_1800a1ee3;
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
        lVar12 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar12 == 0) {
          if (plVar23 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar23 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)*plVar4 == 0) {
              (**(code **)*plVar23)(plVar23);
              LOCK();
              piVar1 = (int *)((longlong)plVar23 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar23 + 8))(plVar23);
              }
            }
          }
        }
        else {
          iVar18 = *(int *)(lVar12 + 0x40);
          if (plVar23 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar23 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)*plVar4 == 0) {
              (**(code **)*plVar23)(plVar23);
              LOCK();
              piVar1 = (int *)((longlong)plVar23 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar23 + 8))(plVar23);
              }
            }
          }
          if (iVar18 < 2) {
            BVar16 = QueryPerformanceFrequency(&local_248);
            dVar6 = 0.0;
            if ((BVar16 != 0) &&
               (BVar16 = QueryPerformanceCounter(&local_208), dVar6 = 0.0, BVar16 != 0)) {
              dVar6 = ((double)local_208.QuadPart / (double)local_248.QuadPart) * dVar13;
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
            local_348 = (undefined ***)(dVar6 - dVar8);
            local_350 = (double)CONCAT44(local_350._4_4_,iVar15);
            local_358 = (double)CONCAT44(local_358._4_4_,0xb5);
            FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] ##[Group %d]## dowork start, consum %lf ms",
                          "CGroupNode::DoWork");
          }
        }
        *(int *)(param_1 + 0x22c) = *(int *)(param_1 + 0x22c) + 1;
        uVar24 = *(undefined4 *)(param_1 + 0xec);
        local_2b0 = 2;
        lStack_290 = local_2c0[2];
        local_298 = local_2c0[1];
        if (lStack_290 != 0) {
          LOCK();
          *(int *)(lStack_290 + 8) = *(int *)(lStack_290 + 8) + 1;
          UNLOCK();
        }
        FUN_1800ffe30(&local_2c0,&local_298,uVar24);
        (**(code **)(*local_2c0 + 8))();
        local_2b0 = 1;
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
        lVar12 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar12 == 0) {
          iVar15 = local_300;
          if (plVar23 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar23 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)*plVar4 == 0) {
              (**(code **)*plVar23)(plVar23);
              LOCK();
              piVar1 = (int *)((longlong)plVar23 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              iVar15 = local_300;
              if (*piVar1 == 0) {
                (**(code **)(*plVar23 + 8))(plVar23);
                iVar15 = local_300;
              }
            }
          }
        }
        else {
          iVar18 = *(int *)(lVar12 + 0x40);
          if (plVar23 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar23 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)*plVar4 == 0) {
              (**(code **)*plVar23)(plVar23);
              LOCK();
              piVar1 = (int *)((longlong)plVar23 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar23 + 8))(plVar23);
              }
            }
          }
          iVar15 = local_300;
          if (iVar18 < 2) {
            BVar16 = QueryPerformanceFrequency(&local_238);
            dVar6 = 0.0;
            if ((BVar16 != 0) &&
               (BVar16 = QueryPerformanceCounter(local_1c8), dVar6 = 0.0, BVar16 != 0)) {
              dVar6 = ((double)local_1c8[0].QuadPart / (double)local_238.QuadPart) * dVar13;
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
            iVar15 = local_300;
            local_348 = (undefined ***)(dVar6 - dVar8);
            local_350 = (double)CONCAT44(local_350._4_4_,local_300);
            local_358 = (double)CONCAT44(local_358._4_4_,0xb8);
            FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] ##[Group %d]## dowork end, consum %lf ms",
                          "CGroupNode::DoWork");
          }
        }
        BVar16 = QueryPerformanceFrequency(&local_228);
        dVar6 = 0.0;
        if ((BVar16 != 0) &&
           (BVar16 = QueryPerformanceCounter(&local_288), dVar6 = 0.0, BVar16 != 0)) {
          dVar6 = ((double)local_288.QuadPart / (double)local_228.QuadPart) * dVar13;
        }
        iVar18 = FUN_1800a7a00(param_1,&local_2e0,&local_2f8);
        if (iVar18 != 0) {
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
          lVar12 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar12 == 0) {
            if (plVar23 != (longlong *)0x0) {
              LOCK();
              plVar4 = plVar23 + 1;
              *(int *)plVar4 = (int)*plVar4 + -1;
              UNLOCK();
              if ((int)*plVar4 == 0) {
                (**(code **)*plVar23)(plVar23);
                LOCK();
                piVar1 = (int *)((longlong)plVar23 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar23 + 8))(plVar23);
                }
              }
            }
            bVar5 = false;
          }
          else {
            bVar5 = *(int *)(lVar12 + 0x40) < 5;
            if (plVar23 != (longlong *)0x0) {
              LOCK();
              plVar4 = plVar23 + 1;
              *(int *)plVar4 = (int)*plVar4 + -1;
              UNLOCK();
              if ((int)*plVar4 == 0) {
                (**(code **)*plVar23)(plVar23);
                LOCK();
                piVar1 = (int *)((longlong)plVar23 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar23 + 8))(plVar23);
                }
              }
            }
          }
          if (bVar5) {
            puVar21 = (undefined8 *)FUN_18008f870(local_e8,iVar18);
            if (0xf < (ulonglong)puVar21[3]) {
              puVar21 = (undefined8 *)*puVar21;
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
            local_338 = local_2f8;
            local_348 = (undefined ***)CONCAT44(local_348._4_4_,iVar15);
            local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
            local_358 = (double)CONCAT44(local_358._4_4_,0xc3);
            local_340 = puVar21;
            FUN_180015b40(&DAT_1802b2230,4,
                          "[%s@%d] ##[Group %d]## prepare output for index %d failed, return %s, nSubModuleProcessStatus %d"
                          ,"CGroupNode::DoWork");
            if (0xf < local_d0) {
              operator_delete(local_e8[0]);
            }
          }
          local_304 = local_2f8;
        }
        BVar16 = QueryPerformanceFrequency(&local_218);
        dVar7 = 0.0;
        if ((BVar16 != 0) &&
           (BVar16 = QueryPerformanceCounter(&local_1d8), dVar7 = 0.0, BVar16 != 0)) {
          dVar7 = ((double)local_1d8.QuadPart / (double)local_218.QuadPart) * dVar13;
        }
        dVar9 = dVar9 + (dVar7 - dVar6);
        if ((local_308 != '\0') && (local_2f4 + iVar15 < *(int *)(param_1 + 0x220))) {
          FUN_1800a8210(param_1,iVar15,&local_2f0,&local_188);
        }
        if (0 < *(int *)(param_1 + 0x228)) {
          FUN_1800da550(*(undefined8 *)(param_1 + 600),(longlong)*(int *)(param_1 + 0x228));
        }
        BVar16 = QueryPerformanceFrequency(&local_260);
        dVar6 = 0.0;
        if ((BVar16 != 0) &&
           (BVar16 = QueryPerformanceCounter(&local_1e8), dVar6 = 0.0, BVar16 != 0)) {
          dVar6 = ((double)local_1e8.QuadPart / (double)local_260.QuadPart) * dVar13;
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
        lVar12 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar12 == 0) {
          if (plVar23 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar23 + 1;
            lVar12 = *plVar4;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)lVar12 == 1) {
              (**(code **)*plVar23)(plVar23);
              LOCK();
              piVar1 = (int *)((longlong)plVar23 + 0xc);
              iVar2 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar2 == 1) {
                (**(code **)(*plVar23 + 8))(plVar23);
              }
            }
          }
        }
        else {
          iVar2 = *(int *)(lVar12 + 0x40);
          if (plVar23 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar23 + 1;
            lVar12 = *plVar4;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)lVar12 == 1) {
              (**(code **)*plVar23)(plVar23);
              LOCK();
              piVar1 = (int *)((longlong)plVar23 + 0xc);
              iVar3 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar23 + 8))(plVar23);
              }
            }
          }
          if (iVar2 < 2) {
            uVar19 = FUN_18001db50();
            local_350 = (double)CONCAT44(local_350._4_4_,iVar15);
            local_358 = (double)CONCAT44(local_358._4_4_,0xdb);
            local_348 = (undefined ***)(dVar6 - dVar8);
            FUN_180015b40(uVar19,1,"[%s@%d] Loop Index[%d],consum %lf ms","CGroupNode::DoWork");
          }
        }
        iVar15 = iVar15 + local_2f4;
      } while (iVar15 < *(int *)(param_1 + 0x220));
      bVar5 = false;
      dVar8 = dVar9;
      local_300 = iVar15;
    }
LAB_1800a1ee3:
    plVar23 = local_2c8;
    if (iVar18 != 0) {
      if (local_2c8 != (longlong *)0x0) {
        LOCK();
        plVar4 = local_2c8 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*local_2c8)(local_2c8);
          LOCK();
          piVar1 = (int *)((longlong)plVar23 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_2c8 + 8))();
          }
        }
      }
      plVar23 = plStack_2e8;
      if (plStack_2e8 != (longlong *)0x0) {
        LOCK();
        plVar4 = plStack_2e8 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plStack_2e8)(plStack_2e8);
          LOCK();
          piVar1 = (int *)((longlong)plVar23 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_2e8 + 8))();
          }
        }
      }
      FUN_18000b690(&local_188);
      plVar23 = plStack_2b8;
      uVar24 = local_304;
      if (plStack_2b8 != (longlong *)0x0) {
        LOCK();
        plVar4 = plStack_2b8 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plStack_2b8)(plStack_2b8);
          LOCK();
          piVar1 = (int *)((longlong)plVar23 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          uVar24 = local_304;
          if (*piVar1 == 0) {
            (**(code **)(*plVar23 + 8))(plVar23);
            uVar24 = local_304;
          }
        }
      }
      goto LAB_1800a2030;
    }
    bVar11 = true;
    local_304 = local_2f8;
    if (bVar5) {
      local_304 = 5;
    }
    if (local_2c8 != (longlong *)0x0) {
      LOCK();
      plVar4 = local_2c8 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      if ((int)*plVar4 == 0) {
        (**(code **)*local_2c8)(local_2c8);
        LOCK();
        piVar1 = (int *)((longlong)plVar23 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_2c8 + 8))();
        }
      }
    }
    plVar23 = plStack_2e8;
    if (plStack_2e8 != (longlong *)0x0) {
      LOCK();
      plVar4 = plStack_2e8 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      if ((int)*plVar4 == 0) {
        (**(code **)*plStack_2e8)(plStack_2e8);
        LOCK();
        piVar1 = (int *)((longlong)plVar23 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_2e8 + 8))();
        }
      }
    }
    FUN_18000b690(&local_188);
    plVar23 = plStack_2b8;
    uVar24 = local_304;
    if (plStack_2b8 != (longlong *)0x0) {
      LOCK();
      plVar4 = plStack_2b8 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      if ((int)*plVar4 == 0) {
        (**(code **)*plStack_2b8)(plStack_2b8);
        LOCK();
        piVar1 = (int *)((longlong)plVar23 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        uVar24 = local_304;
        if (*piVar1 == 0) {
          (**(code **)(*plVar23 + 8))(plVar23);
          uVar24 = local_304;
        }
      }
    }
  }
  local_198 = *(undefined4 *)(param_1 + 0x2c);
  local_194 = 0;
  local_193 = 0;
  local_191 = 0;
  local_190 = *(undefined8 *)(param_1 + 0xf8);
  VM_M_SetInt(&local_198,"ModuStatus",0,iVar18 == 0);
  FUN_18001e4e0(param_1,0);
  *(int *)(param_1 + 0x7c) = iVar18;
  *(undefined4 *)(param_1 + 0x84) = uVar24;
  *(undefined1 *)(param_1 + 0x1b8) = 0;
  *(undefined1 *)(param_1 + 0x260) = 0;
  BVar16 = QueryPerformanceFrequency(&local_280);
  dVar9 = 0.0;
  if ((BVar16 != 0) && (BVar16 = QueryPerformanceCounter(&local_250), dVar9 = 0.0, BVar16 != 0)) {
    dVar9 = ((double)local_250.QuadPart / (double)local_280.QuadPart) * dVar13;
  }
  fVar25 = (float)(dVar9 - dVar10);
  VM_M_SetFloat(&local_198,"ModuRunTime",0,fVar25);
  if (bVar11) {
    if ((DAT_1802b3f70 & 1) == 0) {
      DAT_1802b3f70 = DAT_1802b3f70 | 1;
      FUN_180093940();
      atexit(FUN_1802032e0);
    }
    FUN_180093c40(&DAT_1802b3f80,*(undefined4 *)(param_1 + 0x2c));
  }
  uVar19 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
  local_358 = dVar10;
  local_350 = dVar9;
  FUN_1800ca230(uVar19,*(undefined4 *)(param_1 + 0x2c),fVar25,fVar25);
  if ((DAT_1802b4080 & 1) == 0) {
    DAT_1802b4080 = DAT_1802b4080 | 1;
    FUN_180083100();
    atexit(thunk_FUN_1800831d0);
  }
  FUN_180083420(&DAT_1802b4088,*(undefined4 *)(param_1 + 0x2c),fVar25);
  cVar14 = FUN_18001dbc0(2);
  if (cVar14 != '\0') {
    local_330 = (undefined8 *)FUN_18001ead0(extraout_XMM0_Da_01,local_108,uVar24);
    if (0xf < (ulonglong)local_330[3]) {
      local_330 = (undefined8 *)*local_330;
    }
    pppuVar20 = (undefined ***)(param_1 + 0xa8);
    if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
      pppuVar20 = (undefined ***)*pppuVar20;
    }
    uVar19 = FUN_18001db50();
    local_310 = local_2fc;
    local_320 = local_2d8;
    local_350 = (double)CONCAT44(local_350._4_4_,*(undefined4 *)(param_1 + 0x2c));
    local_358 = (double)CONCAT44(local_358._4_4_,0x117);
    local_348 = pppuVar20;
    local_340 = (undefined8 *)(double)fVar25;
    local_338 = uVar24;
    local_328 = iVar18;
    local_318 = dVar8;
    FUN_180015b40(uVar19,2,
                  "[%s@%d] ##[Group %d]##, [name=%s] finish, module time=%.3fms, status=%d(%s),nErrCode[0x%x]. Process output[%llu] used time[%lf], loop count[%d]."
                  ,"CGroupNode::DoWork");
    if (0xf < local_f0) {
      operator_delete(local_108[0]);
    }
  }
  plVar23 = (longlong *)*local_2e0;
  *local_2e0 = (longlong)local_2e0;
  local_2e0[1] = (longlong)local_2e0;
  local_2fc = uVar24;
  if (plVar23 != local_2e0) {
    do {
      plVar4 = (longlong *)*plVar23;
      FUN_1800a7970(plVar23 + 0x15);
      FUN_1800a04c0(plVar23 + 3);
      operator_delete(plVar23);
      plVar23 = plVar4;
    } while (plVar4 != local_2e0);
  }
  iVar15 = local_2fc;
  operator_delete(local_2e0);
LAB_1800a22b9:
  iVar18 = _Mtx_unlock(local_270);
  if (iVar18 != 0) {
    std::_Throw_C_error(iVar18);
  }
  return iVar15;
}

