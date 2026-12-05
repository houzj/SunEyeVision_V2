
void FUN_1800d1ad0(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined1 local_res8 [8];
  undefined1 local_res10 [8];
  undefined1 local_res18 [8];
  undefined1 local_res20 [8];
  undefined1 local_68 [8];
  undefined1 local_60 [8];
  undefined1 local_58 [8];
  undefined1 local_50 [8];
  undefined1 local_48 [8];
  undefined1 local_40 [8];
  undefined1 local_38 [8];
  undefined1 local_30 [8];
  undefined1 local_28 [8];
  undefined1 local_20 [8];
  
  plVar3 = (longlong *)param_1[0x28];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  plVar3 = (longlong *)param_1[0x26];
  if (plVar3 != (longlong *)0x0) {
    (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != param_1 + 0x23);
    param_1[0x26] = 0;
  }
  plVar3 = (longlong *)param_1[0x26];
  if (plVar3 != (longlong *)0x0) {
    (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != param_1 + 0x23);
    param_1[0x26] = 0;
  }
  FUN_1800d20a0(param_1 + 0x21,local_res8,*(undefined8 *)param_1[0x21],(undefined8 *)param_1[0x21]);
  operator_delete((void *)param_1[0x21]);
  _Mtx_destroy(param_1 + 0x1f);
  _Mtx_destroy(param_1 + 0x1e);
  FUN_18006ec20(param_1 + 0x1c,local_res10,*(undefined8 *)param_1[0x1c],(undefined8 *)param_1[0x1c])
  ;
  operator_delete((void *)param_1[0x1c]);
  FUN_18006ec20(param_1 + 0x1a,local_res18,*(undefined8 *)param_1[0x1a],(undefined8 *)param_1[0x1a])
  ;
  operator_delete((void *)param_1[0x1a]);
  FUN_18006ec20(param_1 + 0x18,local_res20,*(undefined8 *)param_1[0x18],(undefined8 *)param_1[0x18])
  ;
  operator_delete((void *)param_1[0x18]);
  FUN_1800201d0(param_1 + 0x16,local_28,*(undefined8 *)param_1[0x16],(undefined8 *)param_1[0x16]);
  operator_delete((void *)param_1[0x16]);
  FUN_1800d20a0(param_1 + 0x14,local_58,*(undefined8 *)param_1[0x14],(undefined8 *)param_1[0x14]);
  operator_delete((void *)param_1[0x14]);
  FUN_1800d20a0(param_1 + 0x12,local_38,*(undefined8 *)param_1[0x12],(undefined8 *)param_1[0x12]);
  operator_delete((void *)param_1[0x12]);
  FUN_18006ec20(param_1 + 0xc,local_48,*(undefined8 *)param_1[0xc],(undefined8 *)param_1[0xc]);
  operator_delete((void *)param_1[0xc]);
  FUN_18006ec20(param_1 + 10,local_68,*(undefined8 *)param_1[10],(undefined8 *)param_1[10]);
  operator_delete((void *)param_1[10]);
  FUN_18006ec20(param_1 + 8,local_60,*(undefined8 *)param_1[8],(undefined8 *)param_1[8]);
  operator_delete((void *)param_1[8]);
  FUN_18006ec20(param_1 + 6,local_50,*(undefined8 *)param_1[6],(undefined8 *)param_1[6]);
  operator_delete((void *)param_1[6]);
  FUN_18006ec20(param_1 + 4,local_40,*(undefined8 *)param_1[4],(undefined8 *)param_1[4]);
  operator_delete((void *)param_1[4]);
  FUN_18006ec20(param_1 + 2,local_30,*(undefined8 *)param_1[2],(undefined8 *)param_1[2]);
  operator_delete((void *)param_1[2]);
  FUN_18006ec20(param_1,local_20,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x0001800d1d7e. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

