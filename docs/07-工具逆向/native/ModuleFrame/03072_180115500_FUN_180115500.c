
int FUN_180115500(undefined8 param_1,undefined4 *param_2,int *param_3,int param_4,HANDLE param_5,
                 HANDLE param_6,int *param_7)

{
  char *pcVar1;
  char cVar2;
  DWORD DVar3;
  int iVar4;
  BOOL BVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined8 in_stack_ffffffffffffff58;
  undefined4 uVar9;
  undefined1 local_80 [16];
  undefined8 local_70;
  undefined8 local_68;
  undefined1 local_60 [16];
  undefined8 local_50;
  undefined8 local_48;
  undefined1 local_40 [16];
  undefined8 local_30;
  undefined8 local_28;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffff58 >> 0x20);
  lVar7 = 0;
  *param_7 = 0;
  if ((DAT_1802b22a0 == 0) &&
     ((DVar3 = WaitForSingleObject(param_5,0), (DVar3 & 0xffffff7f) == 0 ||
      ((DVar3 != 0x102 && (DVar3 = GetLastError(), DVar3 == 0)))))) {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar6 = FUN_18001db50();
      FUN_180015b40(uVar6,2,"[%s@%d] Error occured just break, module [%d, %s]",
                    "CTopoDataMgr::BatchAddModuleParallelHelper",CONCAT44(uVar9,0xa0d),param_2[1],
                    param_2 + 0x1c);
    }
  }
  else {
    local_68 = 0xf;
    local_70 = 0;
    local_80[0] = 0;
    if (*(char *)(param_2 + 0x12) != '\0') {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (*(char *)((longlong)(param_2 + 0x12) + lVar8) != '\0');
    }
    FUN_180006300(local_80);
    pcVar1 = (char *)(param_2 + 0x1c);
    local_48 = 0xf;
    local_50 = 0;
    local_60[0] = 0;
    lVar8 = lVar7;
    if (*pcVar1 != '\0') {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (pcVar1[lVar8] != '\0');
    }
    FUN_180006300(local_60,pcVar1,lVar8);
    pcVar1 = (char *)(param_2 + 2);
    local_28 = 0xf;
    local_30 = 0;
    local_40[0] = 0;
    if (*pcVar1 != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (pcVar1[lVar7] != '\0');
    }
    FUN_180006300(local_40,pcVar1,lVar7);
    iVar4 = FUN_180113340(param_1,*param_2,param_2[1],local_40,local_60,2,local_80);
    *param_7 = iVar4;
  }
  if ((*param_7 != 0) && (BVar5 = SetEvent(param_5), BVar5 == 0)) {
    GetLastError();
  }
  LOCK();
  iVar4 = *param_3;
  *param_3 = *param_3 + 1;
  UNLOCK();
  if ((iVar4 + 1 == param_4) && (BVar5 = SetEvent(param_6), BVar5 == 0)) {
    GetLastError();
  }
  return *param_7;
}

