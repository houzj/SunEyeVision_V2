
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

DWORD FUN_1800f9180(LPCSTR param_1,longlong param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  double dVar4;
  uint uVar5;
  char cVar6;
  DWORD DVar7;
  BOOL BVar8;
  DWORD DVar9;
  longlong lVar10;
  HANDLE pvVar11;
  undefined8 uVar12;
  LPVOID pvVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong lVar16;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar18;
  undefined8 uVar17;
  SIZE_T dwNumberOfBytesToMap;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar20;
  undefined8 uVar19;
  
  uVar20 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  dVar4 = (double)param_2;
  if (param_2 < 0) {
    dVar4 = dVar4 + DAT_18023a758;
  }
  dVar4 = dVar4 * _DAT_18023a6e0;
  lVar10 = 0;
  if ((DAT_18023a750 <= dVar4) && (dVar4 = dVar4 - DAT_18023a750, dVar4 < DAT_18023a750)) {
    lVar10 = -0x8000000000000000;
  }
  lVar10 = (longlong)dVar4 + lVar10 + 0x80;
  uVar18 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  pvVar11 = CreateFileMappingA((HANDLE)0xffffffffffffffff,(LPSECURITY_ATTRIBUTES)0x0,4,
                               (DWORD)((ulonglong)lVar10 >> 0x20),(DWORD)lVar10,param_1);
  DVar7 = GetLastError();
  *(HANDLE *)(*param_3 + 0x20) = pvVar11;
  lVar16 = 0;
  if (*(longlong *)(*param_3 + 0x20) == 0) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar12 = FUN_18001db50();
      uVar19 = CONCAT44(uVar20,DVar7);
      uVar17 = CONCAT44(uVar18,0x6af);
      FUN_180015b40(uVar12,4,"[%s@%d] Create file mapping failed, name=%s, sys error=%d",
                    "CSingleModuleRst::CreateThenMapShm",uVar17,param_1,uVar19);
      uVar18 = (undefined4)((ulonglong)uVar17 >> 0x20);
      uVar20 = (undefined4)((ulonglong)uVar19 >> 0x20);
    }
  }
  else {
    *(longlong *)(*param_3 + 0x28) = lVar10;
    if (*param_1 != '\0') {
      lVar16 = -1;
      do {
        lVar16 = lVar16 + 1;
      } while (param_1[lVar16] != '\0');
    }
    FUN_180006300(*param_3,param_1,lVar16);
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
    plVar15 = DAT_1802b2240;
    lVar16 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar16 == 0) {
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar16 + 0x40);
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
      if (iVar3 < 3) {
        plVar15 = (longlong *)*param_3;
        if (0xf < (ulonglong)plVar15[3]) {
          plVar15 = (longlong *)*plVar15;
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
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Create file mapping, name=%s, size=%llu",
                      "CSingleModuleRst::CreateThenMapShm",0x6b6,plVar15,lVar10);
        uVar20 = (undefined4)((ulonglong)lVar10 >> 0x20);
      }
    }
    dwNumberOfBytesToMap = *(SIZE_T *)(*param_3 + 0x28);
    pvVar13 = MapViewOfFile(*(HANDLE *)(*param_3 + 0x20),0xf001f,0,0,dwNumberOfBytesToMap);
    uVar18 = (undefined4)(dwNumberOfBytesToMap >> 0x20);
    DVar7 = GetLastError();
    uVar5 = DAT_1802b2218;
    *(LPVOID *)(*param_3 + 0x30) = pvVar13;
    if ((uVar5 & 1) == 0) {
      DAT_1802b2218 = uVar5 | 1;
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
    plVar15 = DAT_1802b2240;
    lVar10 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar10 == 0) {
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar10 + 0x40);
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
      if (iVar3 < 3) {
        plVar15 = (longlong *)*param_3;
        if (0xf < (ulonglong)plVar15[3]) {
          plVar15 = (longlong *)*plVar15;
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
        uVar12 = CONCAT44(uVar18,0x6b9);
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Map view of file, name=%s",
                      "CSingleModuleRst::CreateThenMapShm",uVar12,plVar15);
        uVar18 = (undefined4)((ulonglong)uVar12 >> 0x20);
      }
    }
    if (*(longlong *)(*param_3 + 0x30) != 0) {
      if (DVar7 == 0) {
        return 0;
      }
      goto LAB_1800f960e;
    }
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      plVar15 = (longlong *)*param_3;
      if (0xf < (ulonglong)plVar15[3]) {
        plVar15 = (longlong *)*plVar15;
      }
      uVar12 = FUN_18001db50();
      uVar19 = CONCAT44(uVar20,DVar7);
      uVar17 = CONCAT44(uVar18,0x6bd);
      FUN_180015b40(uVar12,4,"[%s@%d] Map view of file failed, name=%s, sys error=%d",
                    "CSingleModuleRst::CreateThenMapShm",uVar17,plVar15,uVar19);
      uVar18 = (undefined4)((ulonglong)uVar17 >> 0x20);
      uVar20 = (undefined4)((ulonglong)uVar19 >> 0x20);
      DVar7 = 0xe0000015;
      goto LAB_1800f960e;
    }
  }
  DVar7 = 0xe0000015;
LAB_1800f960e:
  if (*(HANDLE *)(*param_3 + 0x20) != (HANDLE)0x0) {
    BVar8 = CloseHandle(*(HANDLE *)(*param_3 + 0x20));
    if ((BVar8 == 0) && (DVar9 = GetLastError(), DVar9 != 0)) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        param_3 = (longlong *)*param_3;
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (longlong *)*param_3;
        }
        uVar12 = FUN_18001db50();
        FUN_180015b40(uVar12,4,"[%s@%d] Close map of file failed, name=%s, sys error=%d",
                      "CSingleModuleRst::CreateThenMapShm",CONCAT44(uVar18,0x6cb),param_3,
                      CONCAT44(uVar20,DVar9));
      }
    }
    else {
      *(undefined8 *)(*param_3 + 0x20) = 0;
      puVar14 = (undefined8 *)*param_3;
      puVar14[2] = 0;
      if (0xf < (ulonglong)puVar14[3]) {
        puVar14 = (undefined8 *)*puVar14;
      }
      *(undefined1 *)puVar14 = 0;
    }
  }
  return DVar7;
}

