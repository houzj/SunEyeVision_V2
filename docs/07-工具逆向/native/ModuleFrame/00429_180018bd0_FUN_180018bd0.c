
void FUN_180018bd0(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  void *_Src;
  uint uVar4;
  uint uVar5;
  char *pcVar6;
  size_t sVar7;
  void *pvVar8;
  ulonglong uVar9;
  void *local_res10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar9 = *param_3;
  if (*param_2 <= uVar9) {
    lVar3 = puVar2[2];
    uVar9 = lVar3 + uVar9;
    if ((ulonglong)puVar2[3] < uVar9) {
      (**(code **)*puVar2)(puVar2,uVar9);
    }
    puVar2[2] = uVar9;
    pvVar8 = (void *)(puVar2[1] + lVar3);
    if (param_3[2] != 0) {
      _Src = (void *)param_3[1];
      sVar7 = (param_3[2] - (longlong)_Src) + (longlong)_Src;
      memmove(pvVar8,_Src,sVar7);
      pvVar8 = (void *)((longlong)pvVar8 + sVar7);
    }
    sVar7 = param_3[4];
    memset(pvVar8,(int)(char)param_3[3],sVar7);
    pcVar6 = (char *)((longlong)*(int *)((longlong)param_3 + 0x2c) + sVar7 + (longlong)pvVar8);
    uVar5 = (uint)param_3[5];
    do {
      pcVar6 = pcVar6 + -1;
      *pcVar6 = ((byte)uVar5 & 7) + 0x30;
      uVar4 = uVar5 >> 3;
      uVar5 = uVar5 >> 3;
    } while (uVar4 != 0);
    return;
  }
  sVar7 = *param_2 - uVar9;
  lVar3 = puVar2[2];
  uVar9 = sVar7 + lVar3 + uVar9;
  if ((ulonglong)puVar2[3] < uVar9) {
    (**(code **)*puVar2)(puVar2,uVar9);
  }
  uVar5 = param_2[2];
  puVar2[2] = uVar9;
  cVar1 = (char)param_2[1];
  pvVar8 = (void *)(puVar2[1] + lVar3);
  local_res10 = pvVar8;
  if (uVar5 == 2) {
    memset(pvVar8,(int)cVar1,sVar7);
    local_res10 = (void *)((longlong)pvVar8 + sVar7);
    FUN_180018b30(param_3,&local_res10);
    return;
  }
  if (uVar5 == 3) {
    uVar9 = sVar7 >> 1;
    memset(pvVar8,(int)cVar1,uVar9);
    local_res10 = (void *)((longlong)pvVar8 + uVar9);
    FUN_180018b30(param_3,&local_res10);
    sVar7 = sVar7 - uVar9;
  }
  else {
    FUN_180018b30(param_3,&local_res10);
  }
  memset(local_res10,(int)cVar1,sVar7);
  return;
}

