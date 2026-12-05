
ulonglong FUN_1801104e0(longlong param_1,longlong param_2,int param_3)

{
  int *piVar1;
  undefined4 uVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  longlong *plVar9;
  undefined4 *puVar10;
  longlong lVar11;
  longlong lVar12;
  longlong lVar13;
  longlong local_60;
  longlong *local_58;
  undefined1 local_50 [16];
  undefined8 local_40;
  undefined8 local_38;
  
  if (param_3 < 1) {
    uVar8 = 0;
  }
  else {
    puVar10 = (undefined4 *)(param_2 + 4);
    lVar13 = 0;
    do {
      local_38 = 0xf;
      local_40 = 0;
      local_50[0] = 0;
      lVar12 = 0;
      if (*(char *)((longlong)puVar10 + 5) != '\0') {
        lVar11 = -1;
        do {
          lVar4 = lVar11 + 6;
          lVar12 = lVar11 + 1;
          lVar11 = lVar11 + 1;
        } while (*(char *)((longlong)puVar10 + lVar4) != '\0');
      }
      FUN_180006300(local_50,(longlong)puVar10 + 5,lVar12);
      uVar6 = FUN_18010fda0(param_1,puVar10[-1],*puVar10,local_50);
      uVar8 = uVar6 & 0xffffffff;
      if ((int)uVar6 != 0) {
        return uVar6;
      }
      FUN_180110c70(param_1,&local_60);
      if (local_60 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18001db50();
          FUN_180015b40(uVar7,4,"[%s@%d] Get loop node failed, id=%d","CTopoDataMgr::BatchAddLoop",
                        0x534,*puVar10);
        }
      }
      else {
        *(bool *)(local_60 + 0x82) = *(char *)(puVar10 + 1) != (char)uVar8;
      }
      plVar9 = local_58;
      if (local_58 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_58 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*local_58)(local_58);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_58 + 8))();
          }
        }
      }
      FUN_1801131b0(param_1,puVar10[-1]);
      uVar2 = *puVar10;
      plVar9 = *(longlong **)(param_1 + 0x100);
      if (plVar9 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar3 = (longlong *)*plVar9;
          if (plVar3 != (longlong *)0x0) {
            (**(code **)(*plVar3 + 0x10))(plVar3,uVar2);
          }
          plVar9 = plVar9 + 1;
        } while (plVar9 != *(longlong **)(param_1 + 0x108));
      }
      lVar13 = lVar13 + 1;
      puVar10 = puVar10 + 0x42;
    } while (lVar13 < param_3);
  }
  return uVar8;
}

