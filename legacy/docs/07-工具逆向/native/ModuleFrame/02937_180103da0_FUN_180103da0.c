
byte * FUN_180103da0(longlong *param_1,byte *param_2,int *param_3)

{
  byte bVar1;
  undefined4 uVar2;
  longlong *plVar3;
  int iVar4;
  undefined8 *puVar5;
  char *_Str2;
  char *_Str1;
  longlong lVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  
  puVar7 = (undefined8 *)0x0;
  puVar9 = puVar7;
  if (param_2 != (byte *)0x0) {
    while( true ) {
      while ((((uint)(int)(char)*param_2 >> 7 & 1) == 0 &&
             (iVar4 = isspace((uint)*param_2), iVar4 != 0))) {
        if ((param_3 != (int *)0x0) && (*param_2 == 10)) {
          *param_3 = *param_3 + 1;
        }
        param_2 = param_2 + 1;
      }
      bVar1 = *param_2;
      if (bVar1 == 0) {
        lVar6 = (**(code **)(*param_1 + 0x30))(param_1);
        if (lVar6 == 0) {
          puVar7 = (undefined8 *)FUN_1801022b0(param_1 + 3);
        }
        FUN_180104930(param_1[1],6,(int)param_1[6],"XMLElement name=%s",puVar7);
        return (byte *)0x0;
      }
      if ((((bVar1 < 0x80) && (iVar4 = isalpha((uint)bVar1), iVar4 == 0)) && (bVar1 != 0x3a)) &&
         (bVar1 != 0x5f)) {
        if (*param_2 == 0x3e) {
          return param_2 + 1;
        }
        if ((*param_2 == 0x2f) && (param_2[1] == 0x3e)) {
          *(undefined4 *)(param_1 + 0xd) = 1;
          return param_2 + 2;
        }
        FUN_180104930(param_1[1],6,(int)param_1[6]);
        return (byte *)0x0;
      }
      puVar5 = (undefined8 *)(**(code **)(*(longlong *)(param_1[1] + 0x188) + 0x10))();
      puVar8 = puVar7;
      if (puVar5 != (undefined8 *)0x0) {
        *puVar5 = tinyxml2::XMLAttribute::vftable;
        *(undefined4 *)(puVar5 + 1) = 0;
        puVar5[2] = 0;
        puVar5[3] = 0;
        *(undefined4 *)(puVar5 + 4) = 0;
        puVar5[5] = 0;
        puVar5[6] = 0;
        *(undefined4 *)(puVar5 + 7) = 0;
        puVar5[8] = 0;
        puVar5[9] = 0;
        puVar8 = puVar5;
      }
      lVar6 = param_1[1];
      puVar8[9] = (longlong *)(lVar6 + 0x188);
      (**(code **)(*(longlong *)(lVar6 + 0x188) + 0x20))();
      uVar2 = *(undefined4 *)(param_1[1] + 0xa0);
      *(undefined4 *)(puVar8 + 7) = uVar2;
      param_2 = (byte *)FUN_180103820(puVar8,param_2,*(undefined1 *)(param_1[1] + 0x69));
      if (param_2 == (byte *)0x0) break;
      _Str2 = (char *)FUN_1801022b0(puVar8 + 1);
      for (lVar6 = param_1[0xe]; lVar6 != 0; lVar6 = *(longlong *)(lVar6 + 0x40)) {
        _Str1 = (char *)FUN_1801022b0(lVar6 + 8);
        if ((_Str1 == _Str2) || (iVar4 = strncmp(_Str1,_Str2,0x7fffffff), iVar4 == 0)) {
          if ((lVar6 != 0) && (lVar6 = FUN_1801022b0(lVar6 + 0x20), lVar6 != 0)) goto LAB_180103fa4;
          break;
        }
      }
      if (puVar9 == (undefined8 *)0x0) {
        param_1[0xe] = (longlong)puVar8;
        puVar9 = puVar8;
      }
      else {
        puVar9[8] = puVar8;
        puVar9 = puVar8;
      }
    }
LAB_180103fa4:
    plVar3 = (longlong *)puVar8[9];
    (**(code **)*puVar8)(puVar8,0);
    (**(code **)(*plVar3 + 0x18))(plVar3,puVar8);
    lVar6 = (**(code **)(*param_1 + 0x30))(param_1);
    if (lVar6 == 0) {
      puVar7 = (undefined8 *)FUN_1801022b0(param_1 + 3);
    }
    FUN_180104930(param_1[1],7,uVar2,"XMLElement name=%s",puVar7);
  }
  return (byte *)0x0;
}

