
void FUN_1806a0910(undefined8 *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  undefined1 auStackX_8 [8];
  
  *param_1 = &UNK_1807eab00;
  plVar1 = (longlong *)param_1[10];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[10] + 8) = param_1[10];
  param_1[0xb] = 0;
  if (plVar2 != (longlong *)param_1[10]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[10]);
  }
  __3_YAXPEAX_Z(param_1[10]);
  DeleteCriticalSection(param_1 + 5);
  FUN_1806a2530(param_1 + 3,auStackX_8,*(undefined8 *)param_1[3],(undefined8 *)param_1[3]);
  __3_YAXPEAX_Z(param_1[3]);
  FUN_18065f870(param_1 + 1,auStackX_8,*(undefined8 *)param_1[1],(undefined8 *)param_1[1]);
  __3_YAXPEAX_Z(param_1[1]);
  *param_1 = &UNK_1807ee068;
  return;
}

