
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180019670(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  void *_Src;
  longlong lVar3;
  size_t sVar4;
  void *pvVar5;
  ulonglong uVar6;
  undefined1 auStack_88 [32];
  void *local_68;
  undefined1 local_60 [32];
  ulonglong local_40;
  
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  puVar2 = (undefined8 *)*param_1;
  uVar6 = *param_3;
  if (uVar6 < *param_2) {
    sVar4 = *param_2 - uVar6;
    lVar3 = puVar2[2];
    uVar6 = sVar4 + lVar3 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    cVar1 = (char)param_2[1];
    pvVar5 = (void *)(puVar2[1] + lVar3);
    local_68 = pvVar5;
    if (param_2[2] == 2) {
      memset(pvVar5,(int)cVar1,sVar4);
      local_68 = (void *)((longlong)pvVar5 + sVar4);
      FUN_1800195e0(param_3,&local_68);
    }
    else {
      if (param_2[2] == 3) {
        uVar6 = sVar4 >> 1;
        memset(pvVar5,(int)cVar1,uVar6);
        local_68 = (void *)((longlong)pvVar5 + uVar6);
        FUN_1800195e0(param_3,&local_68);
        sVar4 = sVar4 - uVar6;
      }
      else {
        FUN_1800195e0(param_3,&local_68);
      }
      memset(local_68,(int)cVar1,sVar4);
    }
  }
  else {
    lVar3 = puVar2[2];
    uVar6 = lVar3 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    pvVar5 = (void *)(puVar2[1] + lVar3);
    if (param_3[2] != 0) {
      _Src = (void *)param_3[1];
      sVar4 = (param_3[2] - (longlong)_Src) + (longlong)_Src;
      memmove(pvVar5,_Src,sVar4);
      pvVar5 = (void *)((longlong)pvVar5 + sVar4);
    }
    sVar4 = param_3[4];
    memset(pvVar5,(int)(char)param_3[3],sVar4);
    lVar3 = FUN_18001c3b0(local_60,param_3[5],(int)param_3[6],0);
    memmove((void *)(sVar4 + (longlong)pvVar5),local_60,lVar3 - (longlong)local_60);
  }
  return;
}

