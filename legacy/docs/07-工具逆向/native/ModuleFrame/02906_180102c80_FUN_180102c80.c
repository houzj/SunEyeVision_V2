
char * FUN_180102c80(longlong *param_1,char *param_2,uint *param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  int iVar4;
  undefined8 uVar5;
  char *pcVar6;
  longlong *plVar7;
  longlong lVar8;
  char *_Str2;
  char *_Str1;
  char *pcVar9;
  char *pcVar10;
  uint *puVar11;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 uVar12;
  longlong *local_68;
  undefined8 local_60;
  uint local_58 [2];
  void *local_50;
  void *pvStack_48;
  
  local_60 = 0xfffffffffffffffe;
  lVar1 = param_1[1];
  *(int *)(lVar1 + 0xa4) = *(int *)(lVar1 + 0xa4) + 1;
  if (*(int *)(lVar1 + 0xa4) == 100) {
    FUN_180104930(lVar1,0x12,*(undefined4 *)(lVar1 + 0xa0),"Element nesting is too deep.");
  }
  pcVar10 = (char *)0x0;
  pcVar6 = pcVar10;
  if ((*(int *)(param_1[1] + 0x6c) == 0) && (param_2 != (char *)0x0)) {
    while (pcVar6 = pcVar10, *param_2 != '\0') {
      local_68 = (longlong *)0x0;
      uVar5 = FUN_180102710(param_1[1],param_2,&local_68);
      plVar3 = local_68;
      if (local_68 == (longlong *)0x0) break;
      lVar2 = local_68[6];
      local_58[0] = 0;
      local_50 = (void *)0x0;
      pvStack_48 = (void *)0x0;
      pcVar6 = (char *)(**(code **)(*local_68 + 0x80))(local_68,uVar5,local_58,param_4);
      if (pcVar6 == (char *)0x0) {
        FUN_180103000(plVar3);
        if (*(int *)(param_1[1] + 0x6c) == 0) {
          FUN_180104930(param_1[1],0xf,(int)lVar2);
        }
LAB_180102fb4:
        pcVar6 = pcVar10;
        if ((local_58[0] & 0x200) != 0) {
          operator_delete__(local_50);
          pcVar6 = (char *)0x0;
        }
        break;
      }
      plVar7 = (longlong *)(**(code **)(*plVar3 + 0x48))();
      pcVar9 = pcVar10;
      if ((plVar7 != (longlong *)0x0) &&
         ((lVar8 = (**(code **)(*param_1 + 0x38))(param_1), lVar8 == 0 ||
          (((longlong *)param_1[7] != (longlong *)0x0 &&
           (((lVar8 = (**(code **)(*(longlong *)param_1[7] + 0x48))(), lVar8 == 0 ||
             ((longlong *)param_1[8] == (longlong *)0x0)) ||
            (lVar8 = (**(code **)(*(longlong *)param_1[8] + 0x48))(), lVar8 == 0)))))))) {
        lVar8 = (**(code **)(*plVar7 + 0x30))(plVar7);
        if (lVar8 == 0) {
          pcVar9 = (char *)FUN_1801022b0(plVar7 + 3);
        }
        pcVar6 = "XMLDeclaration value=%s";
        uVar5 = 0xb;
LAB_180102ecb:
        FUN_180104930(param_1[1],uVar5,(int)lVar2,pcVar6,pcVar9);
        FUN_180103000(plVar3);
        goto LAB_180102fb4;
      }
      plVar7 = (longlong *)(**(code **)(*plVar3 + 8))(plVar3);
      uVar12 = extraout_XMM0_Da;
      if (plVar7 != (longlong *)0x0) {
        iVar4 = (int)plVar7[0xd];
        if (iVar4 != 2) {
          if (local_50 == pvStack_48) {
            if (iVar4 != 0) goto LAB_180102e3c;
          }
          else if (iVar4 == 0) {
            lVar8 = (**(code **)(*plVar7 + 0x30))(plVar7);
            _Str2 = pcVar10;
            if (lVar8 == 0) {
              _Str2 = (char *)FUN_1801022b0(plVar7 + 3);
            }
            _Str1 = (char *)FUN_1801022b0(local_58);
            uVar12 = extraout_XMM0_Da_00;
            if ((_Str1 == _Str2) ||
               (iVar4 = strncmp(_Str1,_Str2,0x7fffffff), uVar12 = extraout_XMM0_Da_01, iVar4 == 0))
            goto LAB_180102e3c;
          }
          lVar8 = (**(code **)(*plVar7 + 0x30))(plVar7);
          if (lVar8 == 0) {
            pcVar9 = (char *)FUN_1801022b0(plVar7 + 3);
          }
          pcVar6 = "XMLElement name=%s";
          uVar5 = 0xe;
          goto LAB_180102ecb;
        }
        if ((param_3 != (uint *)0x0) && (puVar11 = (uint *)(plVar7 + 3), puVar11 != param_3)) {
          if ((*param_3 & 0x200) != 0) {
            operator_delete__(*(void **)(param_3 + 2));
          }
          *param_3 = 0;
          param_3[2] = 0;
          param_3[3] = 0;
          param_3[4] = 0;
          param_3[5] = 0;
          *param_3 = *puVar11;
          *(longlong *)(param_3 + 2) = plVar7[4];
          *(longlong *)(param_3 + 4) = plVar7[5];
          *puVar11 = 0;
          plVar7[4] = 0;
          plVar7[5] = 0;
        }
        (**(code **)(*(longlong *)plVar3[0xc] + 0x20))();
        FUN_180103000(plVar3);
        if ((local_58[0] & 0x200) != 0) {
          operator_delete__(local_50);
        }
        break;
      }
LAB_180102e3c:
      if (plVar3[1] == param_1[1]) {
        FUN_180103050(uVar12,plVar3);
        if (param_1[8] == 0) {
          param_1[8] = (longlong)plVar3;
          param_1[7] = (longlong)plVar3;
          plVar3[9] = 0;
        }
        else {
          *(longlong **)(param_1[8] + 0x50) = plVar3;
          plVar3[9] = param_1[8];
          param_1[8] = (longlong)plVar3;
        }
        plVar3[10] = 0;
        plVar3[2] = (longlong)param_1;
      }
      param_2 = pcVar6;
      if ((local_58[0] & 0x200) != 0) {
        operator_delete__(local_50);
      }
    }
  }
  *(int *)(lVar1 + 0xa4) = *(int *)(lVar1 + 0xa4) + -1;
  return pcVar6;
}

