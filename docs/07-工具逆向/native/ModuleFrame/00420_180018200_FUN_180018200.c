
void FUN_180018200(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  uint uVar2;
  undefined8 *puVar3;
  longlong lVar4;
  void *_Src;
  size_t sVar5;
  void *pvVar6;
  ulonglong uVar7;
  void *local_res10;
  
  puVar3 = (undefined8 *)*param_1;
  uVar7 = *param_3;
  if (*param_2 <= uVar7) {
    lVar4 = puVar3[2];
    uVar7 = lVar4 + uVar7;
    if ((ulonglong)puVar3[3] < uVar7) {
      (**(code **)*puVar3)(puVar3,uVar7);
    }
    puVar3[2] = uVar7;
    pvVar6 = (void *)(puVar3[1] + lVar4);
    if (param_3[2] != 0) {
      _Src = (void *)param_3[1];
      sVar5 = (param_3[2] - (longlong)_Src) + (longlong)_Src;
      memmove(pvVar6,_Src,sVar5);
      pvVar6 = (void *)((longlong)pvVar6 + sVar5);
    }
    sVar5 = param_3[4];
    memset(pvVar6,(int)(char)param_3[3],sVar5);
    FUN_18001ae10(sVar5 + (longlong)pvVar6,(int)param_3[5],*(undefined4 *)((longlong)param_3 + 0x2c)
                  ,0);
    return;
  }
  sVar5 = *param_2 - uVar7;
  lVar4 = puVar3[2];
  uVar7 = sVar5 + lVar4 + uVar7;
  if ((ulonglong)puVar3[3] < uVar7) {
    (**(code **)*puVar3)(puVar3,uVar7);
  }
  uVar2 = param_2[2];
  puVar3[2] = uVar7;
  cVar1 = (char)param_2[1];
  pvVar6 = (void *)(puVar3[1] + lVar4);
  local_res10 = pvVar6;
  if (uVar2 == 2) {
    memset(pvVar6,(int)cVar1,sVar5);
    local_res10 = (void *)((longlong)pvVar6 + sVar5);
    FUN_180018170(param_3,&local_res10);
    return;
  }
  if (uVar2 == 3) {
    uVar7 = sVar5 >> 1;
    memset(pvVar6,(int)cVar1,uVar7);
    local_res10 = (void *)((longlong)pvVar6 + uVar7);
    FUN_180018170(param_3,&local_res10);
    sVar5 = sVar5 - uVar7;
  }
  else {
    FUN_180018170(param_3,&local_res10);
  }
  memset(local_res10,(int)cVar1,sVar5);
  return;
}

