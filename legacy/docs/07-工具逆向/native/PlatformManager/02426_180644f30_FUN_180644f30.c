
void FUN_180644f30(undefined8 *param_1)

{
  undefined8 *puVar1;
  
  *param_1 = &UNK_1807e4998;
  if (7 < (ulonglong)param_1[10]) {
    __3_YAXPEAX_Z(param_1[7]);
  }
  param_1[10] = 7;
  param_1[9] = 0;
  *(undefined2 *)(param_1 + 7) = 0;
  if (0xf < (ulonglong)param_1[6]) {
    __3_YAXPEAX_Z(param_1[3]);
  }
  param_1[6] = 0xf;
  param_1[5] = 0;
  *(undefined1 *)(param_1 + 3) = 0;
  if ((longlong *)param_1[2] != (longlong *)0x0) {
    puVar1 = (undefined8 *)(**(code **)(*(longlong *)param_1[2] + 0x10))();
    if (puVar1 != (undefined8 *)0x0) {
      (**(code **)*puVar1)(puVar1,1);
    }
  }
  return;
}

