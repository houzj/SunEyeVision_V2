
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180118780(longlong param_1,undefined4 param_2)

{
  int *piVar1;
  char cVar2;
  int iVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined4 local_res10 [2];
  
  plVar7 = (longlong *)**(longlong **)(param_1 + 0x50);
  local_res10[0] = param_2;
  if (plVar7 != *(longlong **)(param_1 + 0x50)) {
    do {
      lVar6 = FUN_18007ca20(plVar7 + 5,local_res10);
      if (lVar6 != 0) {
        FUN_18006ded0(plVar7 + 5,local_res10);
      }
      if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar7[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar4 + 0x19);
          plVar7 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar4 + 0x19);
            plVar7 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar2 = *(char *)(plVar7[1] + 0x19);
          plVar5 = (longlong *)plVar7[1];
          plVar4 = plVar7;
          while ((plVar7 = plVar5, cVar2 == '\0' && (plVar4 == (longlong *)plVar7[2]))) {
            cVar2 = *(char *)(plVar7[1] + 0x19);
            plVar5 = (longlong *)plVar7[1];
            plVar4 = plVar7;
          }
        }
      }
    } while (plVar7 != *(longlong **)(param_1 + 0x50));
  }
  plVar7 = (longlong *)**(longlong **)(param_1 + 0x60);
  if (plVar7 != *(longlong **)(param_1 + 0x60)) {
    do {
      lVar6 = FUN_18007ca20(plVar7 + 5,local_res10);
      if (lVar6 != 0) {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        plVar4 = DAT_1802b2240;
        lVar6 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar6 == 0) {
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar5 = plVar4 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar6 + 0x40);
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar5 = plVar4 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
          if (iVar3 < 2) {
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = (longlong *)0x0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Remove connection: %d --> %d",
                          "CTopoDataMgr::RemoveNodeConnection",0xc02,(int)plVar7[4],local_res10[0]);
          }
        }
        FUN_18006ded0(plVar7 + 5,local_res10);
      }
      if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar7[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar4 + 0x19);
          plVar7 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar4 + 0x19);
            plVar7 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar2 = *(char *)(plVar7[1] + 0x19);
          plVar5 = (longlong *)plVar7[1];
          plVar4 = plVar7;
          while ((plVar7 = plVar5, cVar2 == '\0' && (plVar4 == (longlong *)plVar7[2]))) {
            cVar2 = *(char *)(plVar7[1] + 0x19);
            plVar5 = (longlong *)plVar7[1];
            plVar4 = plVar7;
          }
        }
      }
    } while (plVar7 != *(longlong **)(param_1 + 0x60));
  }
  FUN_1800e47f0((undefined8 *)(param_1 + 0x50),local_res10);
  FUN_1800e47f0((undefined8 *)(param_1 + 0x60),local_res10);
  return;
}

