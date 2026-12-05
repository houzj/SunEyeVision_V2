
void FUN_1801da3a0(longlong *param_1,undefined8 param_2,undefined8 param_3,ulonglong *param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  int iVar6;
  undefined8 uVar7;
  longlong *plVar8;
  bool bVar9;
  undefined8 local_res8;
  
  plVar8 = *(longlong **)*param_1;
  if (plVar8 != (longlong *)*param_1) {
    do {
      if (*(char *)((longlong)plVar8 + 0x31) == '\0') {
        bVar9 = (*(byte *)((longlong)plVar8 + 0x32) & 0xf) == 0;
      }
      else {
        iVar6 = FUN_1801deea0(plVar8 + 5);
        bVar9 = 0 < iVar6;
      }
      if (bVar9) {
        if (plVar8[7] == 0) {
          uVar7 = FUN_1801835b0(param_3,param_2,(int)plVar8[4]);
          puVar2 = (undefined8 *)param_4[1];
          local_res8 = uVar7;
          if ((&local_res8 < puVar2) && (puVar3 = (undefined8 *)*param_4, puVar3 <= &local_res8)) {
            if (puVar2 == (undefined8 *)param_4[2]) {
              FUN_18018fd90(param_4,1);
            }
            if ((undefined8 *)param_4[1] != (undefined8 *)0x0) {
              *(undefined8 *)param_4[1] =
                   *(undefined8 *)(*param_4 + ((longlong)&local_res8 - (longlong)puVar3 >> 3) * 8);
            }
            param_4[1] = param_4[1] + 8;
          }
          else {
            if (puVar2 == (undefined8 *)param_4[2]) {
              FUN_18018fd90(param_4,1);
            }
            if ((undefined8 *)param_4[1] != (undefined8 *)0x0) {
              *(undefined8 *)param_4[1] = uVar7;
            }
            param_4[1] = param_4[1] + 8;
          }
        }
        else {
          FUN_1801925c0(param_4,plVar8 + 7);
        }
      }
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar4 + 0x19);
          plVar8 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar4 + 0x19);
            plVar8 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar1 = *(char *)(plVar8[1] + 0x19);
          plVar5 = (longlong *)plVar8[1];
          plVar4 = plVar8;
          while ((plVar8 = plVar5, cVar1 == '\0' && (plVar4 == (longlong *)plVar8[2]))) {
            cVar1 = *(char *)(plVar8[1] + 0x19);
            plVar5 = (longlong *)plVar8[1];
            plVar4 = plVar8;
          }
        }
      }
    } while (plVar8 != (longlong *)*param_1);
  }
  return;
}

