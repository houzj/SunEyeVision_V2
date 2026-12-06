
undefined8 FUN_180655530(longlong param_1,uint param_2,longlong *param_3)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 in_stack_ffffffffffffffc0;
  undefined4 uVar8;
  undefined8 uVar9;
  
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffc0 >> 0x20);
  uVar9 = 0xfffffffffffffffe;
  if (param_2 < 0x80000000) {
    lVar1 = param_1 + 0x178;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    plVar7 = (longlong *)**(longlong **)(param_1 + 0x168);
    if (plVar7 != *(longlong **)(param_1 + 0x168)) {
      do {
        plVar6 = plVar7 + 2;
        cVar3 = FUN_180655720();
        if (cVar3 == '\0') {
          plVar6 = (longlong *)*plVar7;
        }
        else {
          lVar2 = *param_3;
          lVar5 = FUN_1805a2d50(param_3,lVar2,*(undefined8 *)(lVar2 + 8),plVar6);
          if (param_3[1] == 0x555555555555554) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            break;
          }
          param_3[1] = param_3[1] + 1;
          *(longlong *)(lVar2 + 8) = lVar5;
          **(longlong **)(lVar5 + 8) = lVar5;
          cVar3 = FUN_18057a5b0(2);
          if (cVar3 != '\0') {
            if (0xf < (ulonglong)plVar7[5]) {
              plVar6 = (longlong *)*plVar6;
            }
            uVar9 = FUN_18057a310();
            FUN_18057a4b0(uVar9,2,&UNK_1807e4ea8,&UNK_1807e4f88,0x215,plVar6);
          }
          plVar6 = (longlong *)*plVar7;
          *(longlong *)plVar7[1] = *plVar7;
          *(longlong *)(*plVar7 + 8) = plVar7[1];
          *(longlong *)(param_1 + 0x170) = *(longlong *)(param_1 + 0x170) + -1;
          if (0xf < (ulonglong)plVar7[5]) {
            __3_YAXPEAX_Z(plVar7[2]);
          }
          plVar7[5] = 0xf;
          plVar7[4] = 0;
          *(undefined1 *)(plVar7 + 2) = 0;
          __3_YAXPEAX_Z(plVar7);
        }
        plVar7 = plVar6;
      } while (plVar6 != *(longlong **)(param_1 + 0x168));
    }
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
    uVar9 = 0;
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807e4e80,&UNK_1807e4f88,0x209,CONCAT44(uVar8,param_2),uVar9);
    }
    uVar9 = 0xe0000302;
  }
  return uVar9;
}

