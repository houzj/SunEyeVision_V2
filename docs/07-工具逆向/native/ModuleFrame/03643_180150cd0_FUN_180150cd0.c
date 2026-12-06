
void FUN_180150cd0(undefined8 *param_1)

{
  undefined8 *puVar1;
  
  *param_1 = std::
             wstring_convert<std::codecvt_utf8<wchar_t,1114111,0>,wchar_t,std::allocator<wchar_t>,std::allocator<char>_>
             ::vftable;
  if (7 < (ulonglong)param_1[10]) {
    operator_delete((void *)param_1[7]);
  }
  param_1[10] = 7;
  param_1[9] = 0;
  *(undefined2 *)(param_1 + 7) = 0;
  if (0xf < (ulonglong)param_1[6]) {
    operator_delete((void *)param_1[3]);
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

