
void FUN_180175800(undefined8 *param_1)

{
  void *pvVar1;
  undefined1 local_res10 [8];
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  pvVar1 = (void *)*param_1;
  if (pvVar1 != (void *)0x0) {
    FUN_180193c80(pvVar1);
    operator_delete(pvVar1);
  }
  FUN_1800201d0(param_1 + 6,local_res10,*(undefined8 *)param_1[6],(undefined8 *)param_1[6],uVar2);
  operator_delete((void *)param_1[6]);
  pvVar1 = (void *)param_1[4];
  if (pvVar1 != (void *)0x0) {
    FUN_180175aa0(pvVar1);
    operator_delete(pvVar1);
  }
  return;
}

