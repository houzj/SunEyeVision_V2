
longlong FUN_1801a88c0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 *local_50;
  int local_48;
  undefined8 local_40;
  undefined1 local_38 [48];
  
  uVar3 = 0xfffffffffffffffe;
  local_48 = 0;
  FUN_1801a8f60(&local_50);
  local_40 = 0;
  plVar2 = (longlong *)FUN_1801ae510(param_1,local_38,&local_50,param_4,uVar3);
  lVar1 = *plVar2;
  if ((local_48 == 9) && (local_50 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)local_50[3]) {
      operator_delete((void *)*local_50);
    }
    local_50[3] = 0xf;
    local_50[2] = 0;
    *(undefined1 *)local_50 = 0;
    operator_delete(local_50);
  }
  return lVar1 + 0x10;
}

