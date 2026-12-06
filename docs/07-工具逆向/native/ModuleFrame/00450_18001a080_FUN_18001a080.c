
void FUN_18001a080(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  uint uVar2;
  undefined8 *puVar3;
  longlong lVar4;
  void *_Src;
  byte bVar5;
  ulonglong uVar6;
  char *pcVar7;
  size_t sVar8;
  void *pvVar9;
  void *local_res10;
  
  puVar3 = (undefined8 *)*param_1;
  uVar6 = *param_3;
  if (*param_2 <= uVar6) {
    lVar4 = puVar3[2];
    uVar6 = lVar4 + uVar6;
    if ((ulonglong)puVar3[3] < uVar6) {
      (**(code **)*puVar3)(puVar3,uVar6);
    }
    puVar3[2] = uVar6;
    pvVar9 = (void *)(puVar3[1] + lVar4);
    if (param_3[2] != 0) {
      _Src = (void *)param_3[1];
      sVar8 = (param_3[2] - (longlong)_Src) + (longlong)_Src;
      memmove(pvVar9,_Src,sVar8);
      pvVar9 = (void *)((longlong)pvVar9 + sVar8);
    }
    sVar8 = param_3[4];
    memset(pvVar9,(int)(char)param_3[3],sVar8);
    uVar6 = param_3[5];
    pcVar7 = (char *)((longlong)(int)param_3[6] + sVar8 + (longlong)pvVar9);
    do {
      bVar5 = (byte)uVar6;
      pcVar7 = pcVar7 + -1;
      uVar6 = uVar6 >> 3;
      *pcVar7 = (bVar5 & 7) + 0x30;
    } while (uVar6 != 0);
    return;
  }
  sVar8 = *param_2 - uVar6;
  lVar4 = puVar3[2];
  uVar6 = sVar8 + lVar4 + uVar6;
  if ((ulonglong)puVar3[3] < uVar6) {
    (**(code **)*puVar3)(puVar3,uVar6);
  }
  uVar2 = param_2[2];
  puVar3[2] = uVar6;
  cVar1 = (char)param_2[1];
  pvVar9 = (void *)(puVar3[1] + lVar4);
  local_res10 = pvVar9;
  if (uVar2 == 2) {
    memset(pvVar9,(int)cVar1,sVar8);
    local_res10 = (void *)((longlong)pvVar9 + sVar8);
    FUN_180019fd0(param_3,&local_res10);
    return;
  }
  if (uVar2 == 3) {
    uVar6 = sVar8 >> 1;
    memset(pvVar9,(int)cVar1,uVar6);
    local_res10 = (void *)((longlong)pvVar9 + uVar6);
    FUN_180019fd0(param_3,&local_res10);
    sVar8 = sVar8 - uVar6;
  }
  else {
    FUN_180019fd0(param_3,&local_res10);
  }
  memset(local_res10,(int)cVar1,sVar8);
  return;
}

