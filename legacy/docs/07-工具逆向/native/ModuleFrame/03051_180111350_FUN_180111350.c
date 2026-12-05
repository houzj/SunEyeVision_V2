
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180111350(longlong param_1,longlong param_2,int param_3)

{
  char *pcVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong *plVar8;
  char *pcVar9;
  longlong lVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStack_c8 [32];
  undefined1 *local_a8;
  undefined4 local_a0;
  longlong local_98;
  longlong *local_90;
  undefined8 local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  lVar12 = 0;
  if (0 < param_3) {
    pcVar9 = (char *)(param_2 + 8);
    do {
      lVar11 = 0;
      local_48 = 0xf;
      local_50 = 0;
      local_60 = 0;
      if (*pcVar9 != '\0') {
        lVar10 = -1;
        do {
          lVar10 = lVar10 + 1;
        } while (pcVar9[lVar10] != '\0');
      }
      FUN_180006300(&local_60,pcVar9);
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      pcVar1 = pcVar9 + 0x28;
      if (*pcVar1 != '\0') {
        lVar11 = -1;
        do {
          lVar11 = lVar11 + 1;
        } while (pcVar1[lVar11] != '\0');
      }
      FUN_180006300(&local_80,pcVar1,lVar11);
      local_a8 = &local_60;
      iVar6 = FUN_180113f60(param_1,*(undefined4 *)(pcVar9 + -8),*(undefined4 *)(pcVar9 + -4),
                            &local_80);
      if (0xf < local_68) {
        operator_delete((void *)CONCAT71(uStack_7f,local_80));
      }
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      if (0xf < local_48) {
        operator_delete((void *)CONCAT71(uStack_5f,local_60));
      }
      if (iVar6 != 0) {
        return iVar6;
      }
      FUN_1801115d0(param_1,&local_98);
      if (local_98 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18001db50();
          local_a0 = *(undefined4 *)(pcVar9 + -4);
          local_a8 = (undefined1 *)CONCAT44(local_a8._4_4_,0x62b);
          FUN_180015b40(uVar7,4,"[%s@%d] Get group node failed, id=%d","CTopoDataMgr::BatchAddGroup"
                       );
        }
      }
      else {
        *(bool *)(local_98 + 0x82) = pcVar9[0x328] != '\0';
        *(bool *)(local_98 + 0x80) = pcVar9[0x329] != '\0';
      }
      plVar8 = local_90;
      if (local_90 != (longlong *)0x0) {
        LOCK();
        plVar4 = local_90 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*local_90)(local_90);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_90 + 8))();
          }
        }
      }
      FUN_1801131b0(param_1,*(undefined4 *)(pcVar9 + -8));
      uVar3 = *(undefined4 *)(pcVar9 + -4);
      plVar8 = *(longlong **)(param_1 + 0x100);
      if (plVar8 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar4 = (longlong *)*plVar8;
          if (plVar4 != (longlong *)0x0) {
            (**(code **)(*plVar4 + 0x10))(plVar4,uVar3);
          }
          plVar8 = plVar8 + 1;
        } while (plVar8 != *(longlong **)(param_1 + 0x108));
      }
      uVar3 = *(undefined4 *)(pcVar9 + -4);
      plVar8 = *(longlong **)(param_1 + 0x100);
      if (plVar8 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar4 = (longlong *)*plVar8;
          if (plVar4 != (longlong *)0x0) {
            (**(code **)(*plVar4 + 0x20))(plVar4,uVar3);
          }
          plVar8 = plVar8 + 1;
        } while (plVar8 != *(longlong **)(param_1 + 0x108));
      }
      lVar12 = lVar12 + 1;
      pcVar9 = pcVar9 + 0x530;
    } while (lVar12 < param_3);
  }
  return 0;
}

