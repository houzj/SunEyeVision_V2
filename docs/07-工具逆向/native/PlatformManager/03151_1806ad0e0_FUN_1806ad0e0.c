
void FUN_1806ad0e0(longlong param_1,longlong param_2,undefined8 param_3,longlong *param_4)

{
  char cVar1;
  longlong *plVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined *puVar7;
  ulonglong uVar8;
  undefined8 *puStackX_8;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  uStack_20 = 0xfffffffffffffffe;
  puStackX_8 = (undefined8 *)0x180879250;
  puStack_28 = (undefined8 *)0x180879250;
  FUN_1806ac080(param_1 + 0x20,&puStackX_8);
  FUN_1806ac080(param_1 + 0x28,&puStack_28);
  puVar5 = puStack_28;
  puVar4 = puStackX_8;
  plVar2 = *(longlong **)(param_1 + 0x28);
  if (*plVar2 != 0) {
    plVar6 = plVar2 + 2;
    cVar1 = (char)*plVar6;
    while (cVar1 != '\0') {
      if (cVar1 == '\"') {
        if ((longlong)plVar6 - (longlong)plVar2 != 0xf) {
          if (param_2 != 0) {
            fprintf(param_2,&UNK_1807eca38,puStackX_8 + 2,puStack_28 + 2);
          }
          if (param_4 == (longlong *)0x0) goto code_r0x0001806ad321;
          FUN_1806abb70(param_4,puVar4 + 2,*puVar4);
          uVar8 = *(longlong *)*param_4 + 2;
          uVar3 = ((longlong *)*param_4)[1];
          if (uVar3 < uVar8) {
            FUN_1806ab9e0(param_4,uVar3 + uVar8);
          }
          memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807eca40,2);
          *(ulonglong *)*param_4 = uVar8;
          *(undefined1 *)(*param_4 + 0x10 + uVar8) = 0;
          FUN_1806abb70(param_4,puVar5 + 2,*puVar5);
          uVar8 = *(longlong *)*param_4 + 1;
          uVar3 = ((longlong *)*param_4)[1];
          if (uVar3 < uVar8) {
            FUN_1806ab9e0(param_4,uVar3 + uVar8);
          }
          puVar7 = &UNK_1807eca34;
          goto code_r0x0001806ad2fa;
        }
        break;
      }
      plVar6 = (longlong *)((longlong)plVar6 + 1);
      cVar1 = *(char *)plVar6;
    }
  }
  if (param_2 != 0) {
    fprintf(param_2,&UNK_1807ec9f0,puStackX_8 + 2,puStack_28 + 2);
  }
  if (param_4 != (longlong *)0x0) {
    FUN_1806abb70(param_4,puVar4 + 2,*puVar4);
    uVar8 = *(longlong *)*param_4 + 2;
    uVar3 = ((longlong *)*param_4)[1];
    if (uVar3 < uVar8) {
      FUN_1806ab9e0(param_4,uVar3 + uVar8);
    }
    memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807ec9e4,2);
    *(ulonglong *)*param_4 = uVar8;
    *(undefined1 *)(*param_4 + 0x10 + uVar8) = 0;
    FUN_1806abb70(param_4,puVar5 + 2,*puVar5);
    uVar8 = *(longlong *)*param_4 + 1;
    uVar3 = ((longlong *)*param_4)[1];
    if (uVar3 < uVar8) {
      FUN_1806ab9e0(param_4,uVar3 + uVar8);
    }
    puVar7 = &UNK_1807ec9e8;
code_r0x0001806ad2fa:
    memmove(*param_4 + *(longlong *)*param_4 + 0x10,puVar7,1);
    *(ulonglong *)*param_4 = uVar8;
    *(undefined1 *)(*param_4 + 0x10 + uVar8) = 0;
  }
code_r0x0001806ad321:
  if (puVar5 != (undefined8 *)0x180879250) {
    ___V_YAXPEAX_Z(puVar5);
  }
  if (puVar4 != (undefined8 *)0x180879250) {
    ___V_YAXPEAX_Z(puVar4);
  }
  return;
}

