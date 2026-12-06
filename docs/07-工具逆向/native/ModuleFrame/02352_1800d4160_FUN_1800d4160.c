
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800d4160(longlong param_1)

{
  int *piVar1;
  undefined4 uVar2;
  int iVar3;
  double dVar4;
  double dVar5;
  double dVar6;
  longlong *plVar7;
  char cVar8;
  DWORD DVar9;
  BOOL BVar10;
  longlong lVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  ulonglong uVar20;
  undefined1 auStack_1a8 [32];
  longlong local_188;
  int local_180;
  ulonglong local_178;
  undefined8 *local_170;
  double local_168;
  int local_158 [2];
  ulonglong local_150;
  int local_148 [2];
  int local_140;
  undefined4 uStack_13c;
  undefined4 uStack_138;
  undefined4 uStack_134;
  undefined8 local_130;
  longlong *plStack_128;
  int *local_120;
  int *local_118;
  undefined8 *local_110;
  LARGE_INTEGER local_108;
  int *local_100;
  int *local_f8;
  undefined8 *local_f0;
  int *local_e8;
  undefined8 *local_e0;
  LARGE_INTEGER local_d8;
  undefined8 *local_d0;
  LARGE_INTEGER local_c8;
  int *local_c0;
  undefined8 *local_b8;
  undefined8 *local_b0;
  LARGE_INTEGER local_a8;
  undefined8 local_a0;
  undefined8 local_98;
  longlong local_90;
  undefined1 local_88 [8];
  void *local_80 [3];
  ulonglong local_68;
  ulonglong local_60;
  
  dVar6 = DAT_18023a738;
  local_98 = 0xfffffffffffffffe;
  local_60 = DAT_1802a6230 ^ (ulonglong)auStack_1a8;
  while ((DVar9 = WaitForSingleObject(*(HANDLE *)(param_1 + 8),0), (DVar9 & 0xffffff7f) != 0 &&
         ((DVar9 == 0x102 || (DVar9 = GetLastError(), DVar9 != 0))))) {
    DVar9 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x10),0xffffffff);
    if ((DVar9 != 0) && ((DVar9 != 0x80 && (DVar9 != 0x102)))) {
      GetLastError();
    }
    local_158[0] = -1;
    local_150 = 0;
    FUN_1801e5810(param_1);
    if (*(longlong *)(param_1 + 0x58) == 0) {
      BVar10 = ResetEvent(*(HANDLE *)(param_1 + 0x10));
      if (BVar10 == 0) {
        GetLastError();
      }
      FUN_1801e5770(param_1);
    }
    else {
      local_158[0] = *(int *)(**(longlong **)(param_1 + 0x50) + 0x10);
      local_150 = *(ulonglong *)(**(longlong **)(param_1 + 0x50) + 0x18);
      plVar17 = (longlong *)**(undefined8 **)(param_1 + 0x50);
      *(longlong *)plVar17[1] = *plVar17;
      *(longlong *)(*plVar17 + 8) = plVar17[1];
      *(longlong *)(param_1 + 0x58) = *(longlong *)(param_1 + 0x58) + -1;
      operator_delete(plVar17);
      FUN_1801e5770(param_1);
      uVar20 = local_150;
      iVar3 = local_158[0];
      local_130 = 0;
      plStack_128 = (longlong *)0x0;
      local_148[0] = local_158[0];
      lVar11 = FUN_18008e7e0(local_150);
      plVar17 = (longlong *)(lVar11 + 0x60);
      puVar13 = (undefined8 *)*plVar17;
      cVar8 = *(char *)((longlong)puVar13[1] + 0x19);
      puVar18 = puVar13;
      puVar16 = (undefined8 *)puVar13[1];
      while (cVar8 == '\0') {
        if (*(int *)(puVar16 + 4) < local_148[0]) {
          puVar15 = (undefined8 *)puVar16[2];
          puVar16 = puVar18;
        }
        else {
          puVar15 = (undefined8 *)*puVar16;
        }
        puVar18 = puVar16;
        puVar16 = puVar15;
        cVar8 = *(char *)((longlong)puVar15 + 0x19);
      }
      if ((puVar18 == puVar13) || (local_148[0] < *(int *)(puVar18 + 4))) {
        local_c0 = local_148;
        local_188 = FUN_1800d1320(plVar17,local_148[0],&local_c0);
        FUN_1800d13a0(plVar17,&local_b0,puVar18,local_188 + 0x20);
        puVar18 = local_b0;
      }
      if (puVar18[6] == 0) {
        cVar8 = FUN_18001dbc0(4);
        plVar17 = plStack_128;
        if (cVar8 != '\0') {
          puVar13 = (undefined8 *)FUN_18008f870(local_80,0xe0000003);
          if (0xf < (ulonglong)puVar13[3]) {
            puVar13 = (undefined8 *)*puVar13;
          }
          uVar12 = FUN_18001db50();
          local_178 = uVar20;
          local_180 = iVar3;
          local_188 = CONCAT44(local_188._4_4_,0x12d);
          local_170 = puVar13;
          FUN_180015b40(uVar12,4,
                        "[%s@%d] Get result data failed, module id=%d, cache=%d, error code=%s",
                        "CModuleRstDispatcher::DoDispatchWork");
          plVar17 = plStack_128;
          if (0xf < local_68) {
            operator_delete(local_80[0]);
            plVar17 = plStack_128;
          }
        }
      }
      else {
        lVar11 = *(longlong *)puVar18[5];
        uVar12 = *(undefined8 *)(lVar11 + 0x30);
        uVar2 = *(undefined4 *)(lVar11 + 0x20);
        plVar17 = *(longlong **)(lVar11 + 0x18);
        local_130 = *(undefined8 *)(lVar11 + 0x10);
        if (plVar17 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar17 + 1) = (int)plVar17[1] + 1;
          UNLOCK();
        }
        plStack_128 = plVar17;
        local_a0 = uVar12;
        BVar10 = QueryPerformanceFrequency(&local_c8);
        dVar5 = 0.0;
        if ((BVar10 != 0) && (BVar10 = QueryPerformanceCounter(&local_d8), dVar5 = 0.0, BVar10 != 0)
           ) {
          dVar5 = ((double)local_d8.QuadPart / (double)local_c8.QuadPart) * dVar6;
        }
        if (PTR_FUN_1802a6260 != (undefined *)0x0) {
          (*(code *)PTR_FUN_1802a6260)(uVar12,uVar2,DAT_1802b2188);
        }
        cVar8 = FUN_18001dbc0(2);
        if (cVar8 != '\0') {
          BVar10 = QueryPerformanceFrequency(&local_a8);
          dVar4 = 0.0;
          if ((BVar10 != 0) &&
             (BVar10 = QueryPerformanceCounter(&local_108), dVar4 = 0.0, BVar10 != 0)) {
            dVar4 = ((double)local_108.QuadPart / (double)local_a8.QuadPart) * dVar6;
          }
          uVar12 = FUN_18001db50();
          local_170 = (undefined8 *)CONCAT44(local_170._4_4_,uVar2);
          local_178 = uVar20;
          local_180 = iVar3;
          local_188 = CONCAT44(local_188._4_4_,0x129);
          local_168 = dVar4 - dVar5;
          FUN_180015b40(uVar12,2,
                        "[%s@%d] Call user result callback, module id=%d, cache=%d, PB data size=%d,used time %.3f"
                        ,"CModuleRstDispatcher::DoDispatchWork");
        }
      }
      plVar7 = plStack_128;
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar17 = plVar17 + 1;
        *(int *)plVar17 = (int)*plVar17 + -1;
        UNLOCK();
        if ((int)*plVar17 == 0) {
          (**(code **)*plStack_128)(plStack_128);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_128 + 8))();
          }
        }
      }
      local_90 = param_1;
      FUN_1801e5810(param_1);
      puVar13 = *(undefined8 **)(param_1 + 0x70);
      cVar8 = *(char *)((longlong)puVar13[1] + 0x19);
      puVar18 = puVar13;
      puVar16 = (undefined8 *)puVar13[1];
      while (cVar8 == '\0') {
        if ((*(int *)(puVar16 + 4) < local_158[0]) ||
           ((*(int *)(puVar16 + 4) <= local_158[0] && ((ulonglong)puVar16[5] < local_150)))) {
          puVar15 = (undefined8 *)puVar16[2];
        }
        else {
          puVar15 = (undefined8 *)*puVar16;
          puVar18 = puVar16;
        }
        puVar16 = puVar15;
        cVar8 = *(char *)((longlong)puVar15 + 0x19);
      }
      if (((puVar18 == puVar13) || (local_158[0] < *(int *)(puVar18 + 4))) ||
         ((local_158[0] <= *(int *)(puVar18 + 4) && (local_150 < (ulonglong)puVar18[5])))) {
        local_f8 = local_158;
        local_188 = FUN_1800d7810(param_1 + 0x70,local_158[0],&local_f8);
        FUN_1800d7850(param_1 + 0x70,&local_e0,puVar18,local_188 + 0x20);
        puVar18 = local_e0;
      }
      local_140 = *(int *)(puVar18 + 6);
      uStack_13c = *(undefined4 *)((longlong)puVar18 + 0x34);
      uStack_138 = (undefined4)puVar18[7];
      uStack_134 = *(undefined4 *)((longlong)puVar18 + 0x3c);
      uVar20 = puVar18[7];
      puVar13 = *(undefined8 **)(param_1 + 0x60);
      cVar8 = *(char *)((longlong)puVar13[1] + 0x19);
      puVar18 = puVar13;
      puVar16 = (undefined8 *)puVar13[1];
      while (cVar8 == '\0') {
        if ((*(int *)(puVar16 + 4) < local_140) ||
           ((*(int *)(puVar16 + 4) <= local_140 && ((ulonglong)puVar16[5] < uVar20)))) {
          puVar15 = (undefined8 *)puVar16[2];
        }
        else {
          puVar15 = (undefined8 *)*puVar16;
          puVar18 = puVar16;
        }
        puVar16 = puVar15;
        cVar8 = *(char *)((longlong)puVar15 + 0x19);
      }
      if (((puVar18 == puVar13) || (local_140 < *(int *)(puVar18 + 4))) ||
         ((local_140 <= *(int *)(puVar18 + 4) && (uVar20 < (ulonglong)puVar18[5])))) {
        local_e8 = &local_140;
        local_188 = FUN_1800d7790(param_1 + 0x60,local_158[0],&local_e8);
        FUN_1800d74e0(param_1 + 0x60,&local_d0,puVar18,local_188 + 0x20);
        puVar18 = local_d0;
      }
      puVar13 = (undefined8 *)puVar18[6];
      puVar16 = (undefined8 *)puVar13[1];
      cVar8 = *(char *)((longlong)puVar16 + 0x19);
      puVar15 = puVar13;
      puVar19 = puVar16;
      while (cVar8 == '\0') {
        iVar3 = *(int *)(puVar19 + 4);
        if ((iVar3 < local_158[0]) ||
           ((iVar3 <= local_158[0] && ((ulonglong)puVar19[5] < local_150)))) {
          puVar14 = (undefined8 *)puVar19[2];
        }
        else {
          if ((*(char *)((longlong)puVar13 + 0x19) != '\0') &&
             ((local_158[0] < iVar3 ||
              ((local_158[0] <= iVar3 && (local_150 < (ulonglong)puVar19[5])))))) {
            puVar13 = puVar19;
          }
          puVar14 = (undefined8 *)*puVar19;
          puVar15 = puVar19;
        }
        puVar19 = puVar14;
        cVar8 = *(char *)((longlong)puVar14 + 0x19);
      }
      if (*(char *)((longlong)puVar13 + 0x19) == '\0') {
        puVar16 = (undefined8 *)*puVar13;
      }
      cVar8 = *(char *)((longlong)puVar16 + 0x19);
      while (puVar19 = puVar16, puVar16 = puVar15, cVar8 == '\0') {
        if ((local_158[0] < *(int *)(puVar19 + 4)) ||
           ((local_158[0] <= *(int *)(puVar19 + 4) && (local_150 < (ulonglong)puVar19[5])))) {
          puVar16 = (undefined8 *)*puVar19;
        }
        else {
          puVar16 = (undefined8 *)puVar19[2];
          puVar19 = puVar13;
        }
        cVar8 = *(char *)((longlong)puVar16 + 0x19);
        puVar13 = puVar19;
      }
      while (puVar16 != puVar13) {
        if (*(char *)((longlong)puVar16 + 0x19) == '\0') {
          puVar19 = (undefined8 *)puVar16[2];
          if (*(char *)((longlong)puVar19 + 0x19) == '\0') {
            cVar8 = *(char *)((longlong)*puVar19 + 0x19);
            puVar16 = puVar19;
            puVar19 = (undefined8 *)*puVar19;
            while (cVar8 == '\0') {
              cVar8 = *(char *)((longlong)*puVar19 + 0x19);
              puVar16 = puVar19;
              puVar19 = (undefined8 *)*puVar19;
            }
          }
          else {
            cVar8 = *(char *)((longlong)puVar16[1] + 0x19);
            puVar14 = (undefined8 *)puVar16[1];
            puVar19 = puVar16;
            while ((puVar16 = puVar14, cVar8 == '\0' && (puVar19 == (undefined8 *)puVar16[2]))) {
              cVar8 = *(char *)((longlong)puVar16[1] + 0x19);
              puVar14 = (undefined8 *)puVar16[1];
              puVar19 = puVar16;
            }
          }
        }
      }
      FUN_180092660(puVar18 + 6,local_88,puVar15);
      puVar13 = *(undefined8 **)(param_1 + 0x60);
      uVar20 = CONCAT44(uStack_134,uStack_138);
      cVar8 = *(char *)((longlong)puVar13[1] + 0x19);
      puVar18 = puVar13;
      puVar16 = (undefined8 *)puVar13[1];
      while (cVar8 == '\0') {
        if ((*(int *)(puVar16 + 4) < local_140) ||
           ((*(int *)(puVar16 + 4) <= local_140 && ((ulonglong)puVar16[5] < uVar20)))) {
          puVar15 = (undefined8 *)puVar16[2];
        }
        else {
          puVar15 = (undefined8 *)*puVar16;
          puVar18 = puVar16;
        }
        puVar16 = puVar15;
        cVar8 = *(char *)((longlong)puVar15 + 0x19);
      }
      if (((puVar18 == puVar13) || (local_140 < *(int *)(puVar18 + 4))) ||
         ((local_140 <= *(int *)(puVar18 + 4) && (uVar20 < (ulonglong)puVar18[5])))) {
        local_120 = &local_140;
        local_188 = FUN_1800d7790(param_1 + 0x60,local_140,&local_120);
        FUN_1800d74e0(param_1 + 0x60,&local_b8,puVar18,local_188 + 0x20);
        uVar20 = CONCAT44(uStack_134,uStack_138);
        puVar18 = local_b8;
      }
      if (puVar18[7] == 0) {
        puVar13 = *(undefined8 **)(param_1 + 0x30);
        cVar8 = *(char *)((longlong)puVar13[1] + 0x19);
        puVar18 = puVar13;
        puVar16 = (undefined8 *)puVar13[1];
        while (cVar8 == '\0') {
          if ((*(int *)(puVar16 + 4) < local_140) ||
             ((*(int *)(puVar16 + 4) <= local_140 && ((ulonglong)puVar16[5] < uVar20)))) {
            puVar15 = (undefined8 *)puVar16[2];
          }
          else {
            puVar15 = (undefined8 *)*puVar16;
            puVar18 = puVar16;
          }
          puVar16 = puVar15;
          cVar8 = *(char *)((longlong)puVar15 + 0x19);
        }
        if (((puVar18 == puVar13) || (local_140 < *(int *)(puVar18 + 4))) ||
           ((local_140 <= *(int *)(puVar18 + 4) && (uVar20 < (ulonglong)puVar18[5])))) {
          local_118 = &local_140;
          local_188 = FUN_1800d7140(param_1 + 0x30,local_140,&local_118);
          FUN_1800d7180(param_1 + 0x30,&local_110,puVar18,local_188 + 0x20);
          puVar18 = local_110;
        }
        BVar10 = SetEvent((HANDLE)puVar18[6]);
        if (BVar10 == 0) {
          GetLastError();
        }
      }
      FUN_1801e5770(param_1);
      puVar13 = *(undefined8 **)(param_1 + 0x20);
      cVar8 = *(char *)((longlong)puVar13[1] + 0x19);
      puVar18 = puVar13;
      puVar16 = (undefined8 *)puVar13[1];
      while (cVar8 == '\0') {
        if ((*(int *)(puVar16 + 4) < local_158[0]) ||
           ((*(int *)(puVar16 + 4) <= local_158[0] && ((ulonglong)puVar16[5] < local_150)))) {
          puVar15 = (undefined8 *)puVar16[2];
        }
        else {
          puVar15 = (undefined8 *)*puVar16;
          puVar18 = puVar16;
        }
        puVar16 = puVar15;
        cVar8 = *(char *)((longlong)puVar15 + 0x19);
      }
      if (((puVar18 == puVar13) || (local_158[0] < *(int *)(puVar18 + 4))) ||
         ((local_158[0] <= *(int *)(puVar18 + 4) && (local_150 < (ulonglong)puVar18[5])))) {
        local_100 = local_158;
        local_188 = FUN_1800d7140(param_1 + 0x20,local_158[0],&local_100);
        FUN_1800d7180(param_1 + 0x20,&local_f0,puVar18,local_188 + 0x20);
        puVar18 = local_f0;
      }
      BVar10 = SetEvent((HANDLE)puVar18[6]);
      if (BVar10 == 0) {
        GetLastError();
      }
    }
  }
  return;
}

