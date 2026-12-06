
undefined8 FUN_1800d63a0(LARGE_INTEGER param_1,longlong *param_2,undefined8 *param_3,int *param_4)

{
  longlong *plVar1;
  double dVar2;
  double dVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  BOOL BVar7;
  void *pvVar8;
  int *piVar9;
  undefined8 uVar10;
  undefined8 uVar11;
  undefined4 uVar12;
  undefined4 uVar13;
  LARGE_INTEGER local_res8;
  LARGE_INTEGER local_res20;
  undefined8 in_stack_ffffffffffffff68;
  undefined4 uVar15;
  undefined8 uVar14;
  undefined8 in_stack_ffffffffffffff70;
  LARGE_INTEGER local_78;
  LARGE_INTEGER local_70;
  undefined8 local_68;
  undefined8 local_60;
  longlong *plStack_58;
  
  uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff70 >> 0x20);
  local_68 = 0xfffffffffffffffe;
  local_res8 = param_1;
  if (DAT_1802b22a0 == 1) {
    iVar6 = 0x40;
  }
  else {
    iVar6 = (**(code **)(*param_2 + 0x58))(param_2);
  }
  if (*param_4 < iVar6) {
    pvVar8 = operator_new((longlong)iVar6);
    local_60 = 0;
    plStack_58 = (longlong *)0x0;
    FUN_180071f20(&local_60,pvVar8,local_res8.QuadPart & 0xff);
    FUN_18001d870(param_3,&local_60);
    plVar4 = plStack_58;
    if (plStack_58 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_58 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_58)(plStack_58);
        LOCK();
        piVar9 = (int *)((longlong)plVar4 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*plStack_58 + 8))();
        }
      }
    }
    *param_4 = iVar6;
  }
  if (DAT_1802b22a0 == 1) {
    iVar6 = _snprintf_s((char *)*param_3,(longlong)(*param_4 + -1),0xffffffffffffffff,
                        "ModuRstPackPointer_%p",param_2);
    uVar15 = (undefined4)((ulonglong)param_2 >> 0x20);
    if (iVar6 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        piVar9 = _errno();
        uVar10 = FUN_18001db50();
        FUN_180015b40(uVar10,4,"[%s@%d] Format m_chPBPtrBuf failed ,nRet = %d, errno = %d",
                      "CModuleRstDispatcher::ReportPbResult",CONCAT44(uVar15,0x283),
                      CONCAT44(uVar12,0xffffffff),*piVar9);
      }
      return 0xe000001a;
    }
  }
  else {
    cVar5 = FUN_1801a4930(param_2,*param_3,*param_4);
    if (cVar5 == '\0') {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar10 = FUN_18001db50();
        FUN_180015b40(uVar10,4,"[%s@%d] SerializeToArray failed",
                      "CModuleRstDispatcher::ReportPbResult",CONCAT44(uVar15,0x28c));
      }
      return 0xe0000003;
    }
  }
  if (0 < iVar6) {
    dVar3 = 0.0;
    BVar7 = QueryPerformanceFrequency(&local_res20);
    if ((BVar7 == 0) || (BVar7 = QueryPerformanceCounter(&local_res8), BVar7 == 0)) {
      uVar12 = SUB84(DAT_18023a738,0);
      uVar13 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
    }
    else {
      uVar12 = SUB84(DAT_18023a738,0);
      uVar13 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
      dVar3 = ((double)local_res8.QuadPart / (double)local_res20.QuadPart) * DAT_18023a738;
    }
    if (PTR_FUN_1802a6260 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6260)(*param_3,iVar6,DAT_1802b2188);
    }
    BVar7 = QueryPerformanceFrequency(&local_70);
    dVar2 = 0.0;
    if ((BVar7 != 0) && (BVar7 = QueryPerformanceCounter(&local_78), dVar2 = 0.0, BVar7 != 0)) {
      dVar2 = ((double)local_78.QuadPart / (double)local_70.QuadPart) *
              (double)CONCAT44(uVar13,uVar12);
    }
    if (dVar2 - dVar3 <= DAT_18023a708) {
      cVar5 = FUN_18001dbc0(1);
      if (cVar5 == '\0') {
        return 0;
      }
      uVar10 = FUN_18001db50();
      uVar14 = CONCAT44(uVar15,0x29e);
      uVar11 = 1;
    }
    else {
      cVar5 = FUN_18001dbc0(3);
      if (cVar5 == '\0') {
        return 0;
      }
      uVar10 = FUN_18001db50();
      uVar14 = CONCAT44(uVar15,0x29a);
      uVar11 = 3;
    }
    FUN_180015b40(uVar10,uVar11,"[%s@%d] Call result callback, used time %.3f",
                  "CModuleRstDispatcher::ReportPbResult",uVar14,dVar2 - dVar3);
  }
  return 0;
}

