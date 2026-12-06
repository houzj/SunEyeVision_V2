
/* WARNING: Removing unreachable block (ram,0x0001805b1758) */

undefined4 FUN_1805b16c0(undefined8 param_1,undefined8 *param_2,int param_3,longlong *param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  uint uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  ulonglong uVar12;
  
  if (param_2[2] == 0) {
    return 0xffffffff;
  }
  puVar2 = (undefined8 *)*param_4;
  puVar3 = (undefined8 *)*puVar2;
  do {
    if (puVar3 == puVar2) {
      return 0xffffffff;
    }
    plVar4 = (longlong *)puVar3[8];
    plVar11 = (longlong *)*plVar4;
    if (plVar11 != plVar4) {
      uVar5 = param_2[2];
      do {
        uVar6 = plVar11[5];
        plVar10 = plVar11 + 3;
        if (0xf < (ulonglong)plVar11[6]) {
          plVar10 = (longlong *)*plVar10;
        }
        puVar9 = param_2;
        if (0xf < (ulonglong)param_2[3]) {
          puVar9 = (undefined8 *)*param_2;
        }
        uVar12 = uVar6;
        if (uVar5 < uVar6) {
          uVar12 = uVar5;
        }
        if (uVar12 == 0) {
          uVar8 = 0;
        }
        else {
          uVar8 = func_0x00018074660a(puVar9,plVar10);
        }
        if (uVar8 == 0) {
          if (uVar6 <= uVar5) {
            uVar8 = (uint)(uVar5 != uVar6);
            goto code_r0x0001805b179b;
          }
        }
        else {
code_r0x0001805b179b:
          if ((uVar8 == 0) && (param_3 == *(int *)((longlong)plVar11 + 0x14))) {
            return (int)plVar11[2];
          }
        }
        plVar11 = (longlong *)*plVar11;
      } while (plVar11 != plVar4);
    }
    if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
      puVar9 = (undefined8 *)puVar3[2];
      if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar9 + 0x19);
        puVar3 = puVar9;
        puVar9 = (undefined8 *)*puVar9;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar9 + 0x19);
          puVar3 = puVar9;
          puVar9 = (undefined8 *)*puVar9;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar7 = (undefined8 *)puVar3[1];
        puVar9 = puVar3;
        while ((puVar3 = puVar7, cVar1 == '\0' && (puVar9 == (undefined8 *)puVar3[2]))) {
          cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar7 = (undefined8 *)puVar3[1];
          puVar9 = puVar3;
        }
      }
    }
  } while( true );
}

