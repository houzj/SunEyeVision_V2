
undefined8 * FUN_180104b00(undefined8 *param_1)

{
  int iVar1;
  undefined1 *puVar2;
  void *_Dst;
  longlong lVar3;
  
  *param_1 = tinyxml2::XMLPrinter::vftable;
  *(undefined1 *)(param_1 + 1) = 0;
  param_1[2] = param_1 + 3;
  *(undefined4 *)(param_1 + 0xd) = 10;
  *(undefined4 *)((longlong)param_1 + 0x6c) = 0;
  *(undefined1 *)(param_1 + 0xe) = 1;
  param_1[0xf] = 0;
  *(undefined4 *)(param_1 + 0x10) = 0;
  *(undefined4 *)((longlong)param_1 + 0x84) = 0xffffffff;
  *(undefined2 *)(param_1 + 0x11) = 1;
  param_1[0x22] = param_1 + 0x23;
  *(undefined8 *)((longlong)param_1 + 300) = 0x14;
  puVar2 = (undefined1 *)((longlong)param_1 + 0xca);
  lVar3 = 0x40;
  do {
    puVar2[-0x40] = 0;
    *puVar2 = 0;
    puVar2 = puVar2 + 1;
    lVar3 = lVar3 + -1;
  } while (lVar3 != 0);
  *(undefined1 *)((longlong)param_1 + 0xac) = 1;
  *(undefined2 *)(param_1 + 0x16) = 0x101;
  *(undefined1 *)((longlong)param_1 + 0xc6) = 1;
  *(undefined1 *)(param_1 + 0x19) = 1;
  *(undefined1 *)(param_1 + 0x1e) = 1;
  *(undefined1 *)((longlong)param_1 + 0x106) = 1;
  *(undefined1 *)(param_1 + 0x21) = 1;
  if (*(int *)((longlong)param_1 + 300) < *(int *)(param_1 + 0x26) + 1) {
    iVar1 = (*(int *)(param_1 + 0x26) + 1) * 2;
    _Dst = operator_new((longlong)iVar1);
    memcpy(_Dst,(void *)param_1[0x22],(longlong)*(int *)(param_1 + 0x26));
    if ((undefined8 *)param_1[0x22] != param_1 + 0x23) {
      operator_delete__((undefined8 *)param_1[0x22]);
    }
    param_1[0x22] = _Dst;
    *(int *)((longlong)param_1 + 300) = iVar1;
  }
  *(undefined1 *)((longlong)*(int *)(param_1 + 0x26) + param_1[0x22]) = 0;
  *(int *)(param_1 + 0x26) = *(int *)(param_1 + 0x26) + 1;
  return param_1;
}

