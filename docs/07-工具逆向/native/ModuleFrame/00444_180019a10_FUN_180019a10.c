
void FUN_180019a10(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  uint uVar2;
  undefined8 *puVar3;
  longlong lVar4;
  void *_Dst;
  size_t _Size;
  ulonglong uVar5;
  void *local_res10;
  
  puVar3 = (undefined8 *)*param_1;
  uVar5 = *param_3;
  if (*param_2 <= uVar5) {
    lVar4 = puVar3[2];
    uVar5 = lVar4 + uVar5;
    if ((ulonglong)puVar3[3] < uVar5) {
      (**(code **)*puVar3)(puVar3,uVar5);
    }
    puVar3[2] = uVar5;
    local_res10 = (void *)(puVar3[1] + lVar4);
    FUN_180019930(param_3,&local_res10);
    return;
  }
  _Size = *param_2 - uVar5;
  lVar4 = puVar3[2];
  uVar5 = _Size + lVar4 + uVar5;
  if ((ulonglong)puVar3[3] < uVar5) {
    (**(code **)*puVar3)(puVar3,uVar5);
  }
  uVar2 = param_2[2];
  puVar3[2] = uVar5;
  cVar1 = (char)param_2[1];
  _Dst = (void *)(puVar3[1] + lVar4);
  local_res10 = _Dst;
  if (uVar2 == 2) {
    memset(_Dst,(int)cVar1,_Size);
    local_res10 = (void *)((longlong)_Dst + _Size);
    FUN_180019930(param_3,&local_res10);
    return;
  }
  if (uVar2 == 3) {
    uVar5 = _Size >> 1;
    memset(_Dst,(int)cVar1,uVar5);
    local_res10 = (void *)((longlong)_Dst + uVar5);
    FUN_180019930(param_3,&local_res10);
    _Size = _Size - uVar5;
  }
  else {
    FUN_180019930(param_3,&local_res10);
  }
  memset(local_res10,(int)cVar1,_Size);
  return;
}

