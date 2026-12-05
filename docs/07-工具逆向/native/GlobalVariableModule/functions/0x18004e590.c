// rea decompile_all
// name: FUN_18004e590
// address: 0x18004e590
// body: available
// range: 0x18004e590-0x18004e9f9 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_18004e590(longlong param_1)

{
  byte bVar1;
  char cVar2;
  int iVar3;
  uint uVar4;
  _String_val<std::_Simple_types<char>_> *p_Var5;
  undefined8 uVar6;
  longlong lVar7;
  byte *pbVar8;
  char *pcVar9;
  undefined8 *puVar10;
  undefined1 auStack_428 [32];
  char *local_408;
  undefined4 local_400;
  undefined4 local_3f8;
  char local_3e8;
  undefined4 local_3e4;
  longlong local_3e0;
  longlong local_3d8;
  longlong local_3d0;
  longlong local_3c8;
  longlong local_3c0;
  undefined8 local_3b8;
  undefined8 local_3b0;
  undefined8 local_3a8;
  undefined8 local_3a0 [3];
  longlong local_388 [98];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_78 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_58 [64];
  ulonglong local_18;
  
  local_3a8 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_428;
  local_3e4 = 0;
  FUN_18004eed0((_Container_base0 *)(param_1 + 0x30));
  if ((*(longlong *)(param_1 + 0x20) != 0) && (0 < *(int *)(param_1 + 0x28))) {
    FUN_180011300(local_388,1,0);
    iVar3 = FUN_180011a40(local_388,*(char **)(param_1 + 0x20),(longlong)*(int *)(param_1 + 0x28));
    if (iVar3 == 0) {
      local_3c8 = FUN_18001b7b0((longlong)local_388);
      if (local_3c8 == 0) {
        local_3e4 = 0xe0000207;
        FUN_180011470(local_388);
      }
      else {
        local_3c0 = FUN_18001b690(local_3c8,(char *)0x0);
        if (local_3c0 == 0) {
          local_3e4 = 0xe0000207;
          FUN_180011470(local_388);
        }
        else {
          local_3d8 = FUN_18001b690(local_3c0,(char *)0x0);
          if (local_3d8 == 0) {
            local_3e4 = 0xe0000207;
            FUN_180011470(local_388);
          }
          else {
            local_3e8 = '\0';
            for (; local_3d8 != 0; local_3d8 = FUN_18001b6c0(local_3d8,(char *)0x0)) {
              lVar7 = FUN_1800109a0(local_3d8,"Name",(char *)0x0);
              if (lVar7 != 0) {
                pbVar8 = (byte *)FUN_1800109a0(local_3d8,"Name",(char *)0x0);
                lVar7 = (longlong)"Output" - (longlong)pbVar8;
                do {
                  bVar1 = *pbVar8;
                  if (bVar1 != pbVar8[lVar7]) {
                    uVar4 = -(uint)(bVar1 < pbVar8[lVar7]) | 1;
                    goto LAB_18004e7a4;
                  }
                  pbVar8 = pbVar8 + 1;
                } while (bVar1 != 0);
                uVar4 = 0;
LAB_18004e7a4:
                if (uVar4 == 0) {
                  local_3e8 = '\x01';
                  break;
                }
              }
            }
            if (local_3e8 == '\0') {
              local_3e4 = 0xe0000207;
              FUN_180011470(local_388);
            }
            else {
              local_3d0 = FUN_18001b690(local_3d8,(char *)0x0);
              if (local_3d0 == 0) {
                local_3e4 = 0xe0000207;
                FUN_180011470(local_388);
              }
              else {
                local_3e0 = FUN_18001b690(local_3d0,(char *)0x0);
                if (local_3e0 == 0) {
                  local_3e4 = 0xe0000207;
                  FUN_180011470(local_388);
                }
                else {
                  for (; local_3e0 != 0; local_3e0 = FUN_18001b6c0(local_3e0,(char *)0x0)) {
                    lVar7 = FUN_1800109a0(local_3e0,"Others",(char *)0x0);
                    if (lVar7 != 0) {
                      pcVar9 = (char *)FUN_1800109a0(local_3e0,"Others",(char *)0x0);
                      basic_string<>(local_78,pcVar9);
                      lVar7 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_78,
                                            "IsResultShow=t",0);
                      if ((((lVar7 != -1) ||
                           (lVar7 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_78
                                                  ,"IsResultShow=T",0), lVar7 != -1)) &&
                          (lVar7 = FUN_1800109a0(local_3e0,"Name",(char *)0x0), lVar7 != 0)) &&
                         (lVar7 = FUN_1800109a0(local_3e0,"ValueType",(char *)0x0), lVar7 != 0)) {
                        local_3b8 = FUN_1800109a0(local_3e0,"ValueType",(char *)0x0);
                        local_3b0 = FUN_1800109a0(local_3e0,"Name",(char *)0x0);
                        puVar10 = make_pair<>(local_3a0,&local_3b0,&local_3b8);
                        FUN_18004f4a0(local_58,(longlong)puVar10);
                        FUN_18004ed30((_Container_base0 *)(param_1 + 0x30),local_58);
                        FUN_180032df0((basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                       *)local_58);
                      }
                      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                       *)local_78);
                    }
                  }
                  local_3e4 = 0;
                  FUN_180011470(local_388);
                }
              }
            }
          }
        }
      }
    }
    else {
      local_3e4 = 0xe0000204;
      cVar2 = HSlog_ShouldLog(4);
      if (cVar2 != '\0') {
        p_Var5 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar6 = FUN_180003ec0(p_Var5);
        local_3f8 = local_3e4;
        local_400 = 0x14e;
        local_408 = "CVmLogicModuleBase::AnalyzeExtraIO";
        HSlog_LogPrint(4,&DAT_180059c08,uVar6,*(undefined4 *)(param_1 + 0x48));
      }
      FUN_180011470(local_388);
    }
  }
  return local_3e4;
}

