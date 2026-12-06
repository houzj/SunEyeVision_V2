
/* WARNING: Restarted to delay deadcode elimination for space: register */

int FUN_18008b710(ulonglong param_1,longlong *param_2,undefined8 *param_3,int *param_4)

{
  char *_Dst;
  int *piVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong lVar7;
  int iVar8;
  int iVar9;
  int iVar10;
  void *pvVar11;
  longlong *plVar12;
  int iVar13;
  size_t _Size;
  char *pcVar14;
  size_t _Size_00;
  size_t _Size_01;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  ulonglong local_res8;
  int local_res10 [2];
  undefined8 *local_res18;
  int *local_res20;
  int local_a4;
  char *local_a0;
  longlong *plStack_98;
  void *local_90;
  longlong *plStack_88;
  void *local_80;
  longlong *plStack_78;
  char *local_70;
  longlong *plStack_68;
  void *local_60;
  longlong *plStack_58;
  longlong *local_48;
  undefined8 local_40;
  
  local_40 = 0xfffffffffffffffe;
  puVar4 = (undefined8 *)*param_2;
  local_res20 = param_4;
  local_res18 = param_3;
  local_res8 = param_1;
  for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
    if (*(char *)(puVar5[2] + 0xea) != '\0') {
      uVar3 = *(undefined4 *)(puVar5[2] + 0x50);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_18010b280(&DAT_1802b2890,uVar3);
    }
  }
  local_a4 = 0;
  local_res10[0] = 0;
  local_res8 = local_res8 & 0xffffffff00000000;
  local_60 = (void *)0x0;
  plStack_58 = (longlong *)0x0;
  local_80 = (void *)0x0;
  plStack_78 = (longlong *)0x0;
  local_90 = (void *)0x0;
  plStack_88 = (longlong *)0x0;
  local_a0 = (char *)0x0;
  plStack_98 = (longlong *)0x0;
  iVar10 = FUN_1800861a0(0,param_2,&local_60,&local_a4);
  if (((iVar10 == 0) &&
      (iVar10 = FUN_180088290(extraout_XMM0_Da,param_2,&local_80,local_res10), iVar10 == 0)) &&
     (iVar10 = FUN_18008a430(extraout_XMM0_Da_00,param_2,&local_90,&local_res8), iVar9 = local_a4,
     iVar2 = local_res10[0], iVar10 == 0)) {
    iVar8 = (int)local_res8;
    _Size = (size_t)(int)local_res8;
    _Size_00 = (size_t)local_res10[0];
    _Size_01 = (size_t)local_a4;
    iVar13 = local_a4 + 0x28 + (int)local_res8 + local_res10[0];
    pvVar11 = operator_new((longlong)iVar13);
    local_70 = (char *)0x0;
    plStack_68 = (longlong *)0x0;
    FUN_180071f20(&local_70,pvVar11,(undefined1)local_res8);
    plVar12 = plStack_68;
    pcVar14 = local_70;
    plStack_98 = plStack_68;
    local_a0 = local_70;
    sprintf_s(local_70,(longlong)iVar13,"%08x%08x%08x%08x%08x",0x440);
    _Dst = pcVar14 + 0x28;
    if ((0 < iVar9) && (local_60 != (void *)0x0)) {
      memcpy(_Dst,local_60,_Size_01);
    }
    if ((0 < iVar2) && (local_80 != (void *)0x0)) {
      memcpy(_Dst + _Size_01,local_80,_Size_00);
    }
    if ((0 < iVar8) && (local_90 != (void *)0x0)) {
      memcpy(_Dst + _Size_01 + _Size_00,local_90,_Size);
    }
    if (plVar12 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
      UNLOCK();
      plVar12 = plStack_68;
      pcVar14 = local_70;
    }
    plVar6 = (longlong *)local_res18[1];
    local_res18[1] = plVar12;
    *local_res18 = pcVar14;
    local_48 = plVar6;
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar12 = plVar6 + 1;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)*plVar12 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar1 = (int *)((longlong)plVar6 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_48 + 8))();
        }
      }
    }
    *local_res20 = iVar13;
  }
  plVar12 = plStack_98;
  if (plStack_98 != (longlong *)0x0) {
    LOCK();
    plVar6 = plStack_98 + 1;
    lVar7 = *plVar6;
    *(int *)plVar6 = (int)*plVar6 + -1;
    UNLOCK();
    if ((int)lVar7 == 1) {
      (**(code **)*plStack_98)(plStack_98);
      LOCK();
      piVar1 = (int *)((longlong)plVar12 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plStack_98 + 8))();
      }
    }
  }
  plVar12 = plStack_88;
  if (plStack_88 != (longlong *)0x0) {
    LOCK();
    plVar6 = plStack_88 + 1;
    lVar7 = *plVar6;
    *(int *)plVar6 = (int)*plVar6 + -1;
    UNLOCK();
    if ((int)lVar7 == 1) {
      (**(code **)*plStack_88)(plStack_88);
      LOCK();
      piVar1 = (int *)((longlong)plVar12 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plStack_88 + 8))();
      }
    }
  }
  plVar12 = plStack_78;
  if (plStack_78 != (longlong *)0x0) {
    LOCK();
    plVar6 = plStack_78 + 1;
    lVar7 = *plVar6;
    *(int *)plVar6 = (int)*plVar6 + -1;
    UNLOCK();
    if ((int)lVar7 == 1) {
      (**(code **)*plStack_78)(plStack_78);
      LOCK();
      piVar1 = (int *)((longlong)plVar12 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plStack_78 + 8))();
      }
    }
  }
  plVar12 = plStack_58;
  if (plStack_58 != (longlong *)0x0) {
    LOCK();
    plVar6 = plStack_58 + 1;
    lVar7 = *plVar6;
    *(int *)plVar6 = (int)*plVar6 + -1;
    UNLOCK();
    if ((int)lVar7 == 1) {
      (**(code **)*plStack_58)(plStack_58);
      LOCK();
      piVar1 = (int *)((longlong)plVar12 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plStack_58 + 8))();
      }
    }
  }
  return iVar10;
}

