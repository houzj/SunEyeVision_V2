
void FUN_1801acbf0(longlong param_1,ulonglong param_2)

{
  char cVar1;
  longlong *plVar2;
  longlong *_Memory;
  void *pvVar3;
  void *local_68;
  undefined8 local_60;
  longlong local_58;
  void *local_50;
  longlong local_48;
  undefined8 local_40;
  void *local_38;
  
  local_40 = 0xfffffffffffffffe;
  local_50 = (void *)((ulonglong)local_50 & 0xffffffff00000000);
  if (*(longlong *)(param_1 + 0x28) == 0) {
    pvVar3 = malloc(0x18);
  }
  else {
    pvVar3 = (void *)FUN_1801a7550(*(longlong *)(param_1 + 0x28),0x18);
  }
  local_58 = *(longlong *)(param_1 + 0x28);
  local_68 = (void *)0x0;
  local_60 = 0;
  local_50 = pvVar3;
  local_68 = (void *)FUN_1801acd50(&local_68);
  local_38 = pvVar3;
  if (pvVar3 != (void *)0x0) {
    local_48 = local_58;
    FUN_1801a8090(pvVar3,&local_68,&local_48);
  }
  cVar1 = *(char *)((longlong)*(longlong **)((longlong)local_68 + 8) + 0x19);
  _Memory = *(longlong **)((longlong)local_68 + 8);
  while (cVar1 == '\0') {
    FUN_1801acff0(&local_68,_Memory[2]);
    plVar2 = (longlong *)*_Memory;
    if (local_58 == 0) {
      free(_Memory);
    }
    _Memory = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  *(void **)((longlong)local_68 + 8) = local_68;
  *(void **)local_68 = local_68;
  *(void **)((longlong)local_68 + 0x10) = local_68;
  local_60 = 0;
  if (local_58 == 0) {
    free(local_68);
  }
  FUN_1801a90f0(param_1,param_2 ^ 1,pvVar3);
  FUN_1801a90f0(param_1,param_2,pvVar3);
  *(void **)(*(longlong *)(param_1 + 0x20) + (param_2 ^ 1) * 8) = pvVar3;
  *(void **)(*(longlong *)(param_1 + 0x20) + param_2 * 8) = pvVar3;
  return;
}

