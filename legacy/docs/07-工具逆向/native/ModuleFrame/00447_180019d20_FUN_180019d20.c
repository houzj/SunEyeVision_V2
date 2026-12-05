
void FUN_180019d20(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  uint uVar2;
  undefined8 *puVar3;
  longlong lVar4;
  void *_Src;
  char *pcVar5;
  byte bVar6;
  ulonglong uVar7;
  size_t sVar8;
  void *pvVar9;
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
    pvVar9 = (void *)(puVar3[1] + lVar4);
    if (param_3[2] != 0) {
      _Src = (void *)param_3[1];
      sVar8 = (param_3[2] - (longlong)_Src) + (longlong)_Src;
      memmove(pvVar9,_Src,sVar8);
      pvVar9 = (void *)((longlong)pvVar9 + sVar8);
    }
    sVar8 = param_3[4];
    memset(pvVar9,(int)(char)param_3[3],sVar8);
    uVar7 = param_3[5];
    pcVar5 = (char *)((longlong)(int)param_3[6] + sVar8 + (longlong)pvVar9);
    do {
      bVar6 = (byte)uVar7;
      pcVar5 = pcVar5 + -1;
      uVar7 = uVar7 >> 1;
      *pcVar5 = (bVar6 & 1) + 0x30;
    } while (uVar7 != 0);
    return;
  }
  sVar8 = *param_2 - uVar7;
  lVar4 = puVar3[2];
  uVar7 = sVar8 + lVar4 + uVar7;
  if ((ulonglong)puVar3[3] < uVar7) {
    (**(code **)*puVar3)(puVar3,uVar7);
  }
  uVar2 = param_2[2];
  puVar3[2] = uVar7;
  cVar1 = (char)param_2[1];
  pvVar9 = (void *)(puVar3[1] + lVar4);
  local_res10 = pvVar9;
  if (uVar2 == 2) {
    memset(pvVar9,(int)cVar1,sVar8);
    local_res10 = (void *)((longlong)pvVar9 + sVar8);
    FUN_180019c70(param_3,&local_res10);
    return;
  }
  if (uVar2 == 3) {
    uVar7 = sVar8 >> 1;
    memset(pvVar9,(int)cVar1,uVar7);
    local_res10 = (void *)((longlong)pvVar9 + uVar7);
    FUN_180019c70(param_3,&local_res10);
    sVar8 = sVar8 - uVar7;
  }
  else {
    FUN_180019c70(param_3,&local_res10);
  }
  memset(local_res10,(int)cVar1,sVar8);
  return;
}

