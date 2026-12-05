
undefined8 FUN_180655d20(longlong param_1,uint param_2,longlong param_3,longlong *param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong lVar3;
  char cVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined8 in_stack_ffffffffffffffb0;
  undefined4 uVar10;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  if (param_2 < 0x80000000) {
    lVar1 = param_1 + 0x178;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    puVar2 = *(undefined8 **)(param_1 + 0x168);
    for (puVar8 = (undefined8 *)*puVar2; puVar8 != puVar2; puVar8 = (undefined8 *)*puVar8) {
      plVar9 = puVar8 + 2;
      cVar4 = FUN_180655720();
      if (cVar4 != '\0') {
        if (*(longlong *)(param_3 + 0x10) != 0) {
          cVar4 = FUN_180655940();
          if (cVar4 == '\0') goto code_r0x000180655e96;
        }
        lVar3 = *param_4;
        lVar6 = FUN_1805a2d50(param_4,lVar3,*(undefined8 *)(lVar3 + 8),plVar9);
        if (param_4[1] == 0x555555555555554) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_4[1] = param_4[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar6;
        **(longlong **)(lVar6 + 8) = lVar6;
        cVar4 = FUN_18057a5b0(1);
        if (cVar4 != '\0') {
          if (0xf < (ulonglong)puVar8[5]) {
            plVar9 = (longlong *)*plVar9;
          }
          uVar5 = func_0x000180577f10(param_3);
          uVar7 = FUN_18057a310();
          FUN_18057a4b0(uVar7,1,&UNK_1807e5070,&UNK_1807e5048,0x2a9,plVar9,param_2,uVar5);
        }
      }
code_r0x000180655e96:
    }
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
    uVar5 = 0;
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807e4e80,&UNK_1807e5048,0x295,CONCAT44(uVar10,param_2));
    }
    uVar5 = 0xe0000302;
  }
  return uVar5;
}

