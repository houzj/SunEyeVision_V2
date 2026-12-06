
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_180114650(longlong param_1,undefined8 *param_2,undefined4 param_3)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  double dVar4;
  double dVar5;
  char cVar6;
  BOOL BVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined1 *puVar10;
  undefined1 auStack_e8 [32];
  undefined4 local_c8;
  double local_c0;
  undefined1 *local_b8;
  LARGE_INTEGER local_a8;
  LARGE_INTEGER local_a0;
  LARGE_INTEGER local_98;
  LARGE_INTEGER local_90;
  undefined8 local_88;
  undefined8 uStack_80;
  undefined8 local_78;
  undefined8 *local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_78 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  local_70 = param_2;
  FUN_180006300(&local_68,&DAT_18021cf35,0);
  BVar7 = QueryPerformanceFrequency(&local_90);
  dVar5 = 0.0;
  if (BVar7 != 0) {
    BVar7 = QueryPerformanceCounter(&local_98);
    dVar5 = 0.0;
    if (BVar7 != 0) {
      dVar5 = ((double)local_98.QuadPart / (double)local_90.QuadPart) * DAT_18023a738;
    }
  }
  BVar7 = ResetEvent(*(HANDLE *)(param_1 + 0x148));
  if (BVar7 == 0) {
    GetLastError();
  }
  FUN_180006300(&local_68,"Parallel",8);
  local_88 = 0;
  uStack_80 = 0;
  uVar9 = *param_2;
  if (param_2[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_2[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_88,uVar9);
  uVar8 = FUN_180114880(param_1,&local_88,param_3);
  BVar7 = SetEvent(*(HANDLE *)(param_1 + 0x148));
  if (BVar7 == 0) {
    GetLastError();
  }
  BVar7 = QueryPerformanceFrequency(&local_a8);
  dVar4 = 0.0;
  if (BVar7 != 0) {
    BVar7 = QueryPerformanceCounter(&local_a0);
    dVar4 = 0.0;
    if (BVar7 != 0) {
      dVar4 = ((double)local_a0.QuadPart / (double)local_a8.QuadPart) * DAT_18023a738;
    }
  }
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    puVar10 = &local_68;
    if (0xf < local_50) {
      puVar10 = (undefined1 *)CONCAT71(uStack_67,local_68);
    }
    uVar9 = FUN_18001db50();
    local_c8 = 0x8e9;
    local_c0 = dVar4 - dVar5;
    local_b8 = puVar10;
    FUN_180015b40(uVar9,2,"[%s@%d] [time]Batch add module used %.3f ms, method is: %s",
                  "CTopoDataMgr::AsyncBatchAddModule");
  }
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
  }
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  plVar3 = (longlong *)param_2[1];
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
  return uVar8;
}

