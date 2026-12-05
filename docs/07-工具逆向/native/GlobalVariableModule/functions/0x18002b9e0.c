// rea decompile_all
// name: FUN_18002b9e0
// address: 0x18002b9e0
// body: available
// range: 0x18002b9e0-0x18002c06e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18002b9e0(undefined8 param_1,undefined8 *param_2,
             basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_3,char param_4)

{
  byte bVar1;
  uint uVar2;
  longlong lVar3;
  byte *pbVar4;
  char *pcVar5;
  undefined1 auStack_528 [32];
  undefined4 local_508;
  undefined4 local_500;
  undefined4 local_4f8;
  undefined8 local_4f0;
  longlong local_4e8;
  undefined4 local_4e0;
  undefined4 local_4d8;
  undefined4 *local_4d0;
  undefined4 local_4c8;
  undefined4 local_4c4;
  undefined4 local_4c0;
  __uint64 local_4b8;
  undefined4 local_4b0;
  undefined4 local_4ac;
  undefined4 local_4a8;
  undefined4 local_4a4;
  __uint64 local_4a0;
  longlong local_498;
  char *local_490;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_488;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_480;
  longlong local_478;
  longlong local_470;
  undefined8 local_468;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_460 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_440 [40];
  char local_418 [1024];
  ulonglong local_18;
  
  local_468 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_528;
  local_4d8 = 0xe00000ff;
  lVar3 = FUN_180009510(param_2);
  if (*(int *)(lVar3 + 0x450) != 0) {
    lVar3 = FUN_180009510(param_2);
    pbVar4 = (byte *)(lVar3 + 0x129);
    lVar3 = (longlong)"string" - (longlong)pbVar4;
    do {
      bVar1 = *pbVar4;
      if (bVar1 != pbVar4[lVar3]) {
        uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
        goto LAB_18002ba71;
      }
      pbVar4 = pbVar4 + 1;
    } while (bVar1 != 0);
    uVar2 = 0;
LAB_18002ba71:
    if (uVar2 == 0) {
      lVar3 = FUN_180009510(param_2);
      if ((*(longlong *)(lVar3 + 0x468) != 0) &&
         (lVar3 = FUN_180009510(param_2), **(longlong **)(lVar3 + 0x468) != 0)) {
        lVar3 = FUN_180009510(param_2);
        local_4a0 = (__uint64)*(uint *)(*(longlong *)(lVar3 + 0x468) + 8);
        lVar3 = FUN_180009510(param_2);
        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                  (param_3,(char *)**(undefined8 **)(lVar3 + 0x468),local_4a0);
        local_4d8 = 0;
      }
    }
    else {
      lVar3 = FUN_180009510(param_2);
      pbVar4 = (byte *)(lVar3 + 0x129);
      lVar3 = (longlong)&DAT_180057b34 - (longlong)pbVar4;
      do {
        bVar1 = *pbVar4;
        if (bVar1 != pbVar4[lVar3]) {
          uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
          goto LAB_18002bb5c;
        }
        pbVar4 = pbVar4 + 1;
      } while (bVar1 != 0);
      uVar2 = 0;
LAB_18002bb5c:
      if (uVar2 == 0) {
        lVar3 = FUN_180009510(param_2);
        if (*(longlong *)(lVar3 + 0x458) != 0) {
          FUN_180009510(param_2);
          local_480 = FUN_18001b450(local_440);
          FUN_180003b30(param_3,(basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_480);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_440);
          local_4d8 = 0;
        }
      }
      else {
        lVar3 = FUN_180009510(param_2);
        pbVar4 = (byte *)(lVar3 + 0x129);
        lVar3 = (longlong)"float" - (longlong)pbVar4;
        do {
          bVar1 = *pbVar4;
          if (bVar1 != pbVar4[lVar3]) {
            uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
            goto LAB_18002bc10;
          }
          pbVar4 = pbVar4 + 1;
        } while (bVar1 != 0);
        uVar2 = 0;
LAB_18002bc10:
        if ((uVar2 == 0) && (lVar3 = FUN_180009510(param_2), *(longlong *)(lVar3 + 0x460) != 0)) {
          lVar3 = FUN_180009510(param_2);
          local_488 = FUN_18001b650(local_460,**(float **)(lVar3 + 0x460));
          FUN_180003b30(param_3,(basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_488);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_460);
          local_4d8 = 0;
        }
      }
    }
    if (param_4 != '\0') {
      lVar3 = FUN_180009510(param_2);
      pbVar4 = (byte *)(lVar3 + 0x129);
      lVar3 = (longlong)"IMAGE" - (longlong)pbVar4;
      do {
        bVar1 = *pbVar4;
        if (bVar1 != pbVar4[lVar3]) {
          uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
          goto LAB_18002bcd1;
        }
        pbVar4 = pbVar4 + 1;
      } while (bVar1 != 0);
      uVar2 = 0;
LAB_18002bcd1:
      if (((uVar2 == 0) && (lVar3 = FUN_180009510(param_2), *(longlong *)(lVar3 + 0x470) != 0)) &&
         (lVar3 = FUN_180009510(param_2), *(int *)(lVar3 + 0x450) == 4)) {
        local_4c0 = 0;
        lVar3 = FUN_180009510(param_2);
        local_4d0 = *(undefined4 **)(*(longlong *)(lVar3 + 0x470) + 0x238);
        if (local_4d0 == (undefined4 *)0x0) {
          local_4b0 = 0xe0000018;
          FUN_180016480((longlong)param_2);
          return local_4b0;
        }
        local_4c0 = *local_4d0;
        local_4c8 = 0;
        lVar3 = FUN_180009510(param_2);
        local_4d0 = *(undefined4 **)(*(longlong *)(lVar3 + 0x470) + 0x368);
        if (local_4d0 == (undefined4 *)0x0) {
          local_4ac = 0xe0000018;
          FUN_180016480((longlong)param_2);
          return local_4ac;
        }
        local_4c8 = *local_4d0;
        local_4c4 = 0;
        lVar3 = FUN_180009510(param_2);
        local_4d0 = *(undefined4 **)(*(longlong *)(lVar3 + 0x470) + 0x498);
        if (local_4d0 == (undefined4 *)0x0) {
          local_4a4 = 0xe0000018;
          FUN_180016480((longlong)param_2);
          return local_4a4;
        }
        local_4c4 = *local_4d0;
        lVar3 = FUN_180009510(param_2);
        if ((*(longlong *)(*(longlong *)(lVar3 + 0x470) + 0x118) != 0) &&
           (lVar3 = FUN_180009510(param_2),
           **(longlong **)(*(longlong *)(lVar3 + 0x470) + 0x118) != 0)) {
          local_418[0] = '\0';
          pcVar5 = local_418;
          for (lVar3 = 0x3ff; pcVar5 = pcVar5 + 1, lVar3 != 0; lVar3 = lVar3 + -1) {
            *pcVar5 = '\0';
          }
          lVar3 = FUN_180009510(param_2);
          local_478 = 0;
          local_470 = *(longlong *)(*(longlong *)(lVar3 + 0x470) + 0x118);
          lVar3 = FUN_180009510(param_2);
          local_498 = *(longlong *)(*(longlong *)(lVar3 + 0x470) + 0x118) + 0x10;
          lVar3 = FUN_180009510(param_2);
          local_4e0 = *(undefined4 *)(local_470 + 8 + local_478);
          local_4e8 = local_498;
          local_4f0 = **(undefined8 **)(*(longlong *)(lVar3 + 0x470) + 0x118);
          local_4f8 = local_4c4;
          local_500 = local_4c8;
          local_508 = local_4c0;
          _snprintf_s(local_418,0x400,0x3ff,
                      "ImageWidth:%d*ImageHeight:%d*ImagePixelformat:%d*ImageData:%p*ShareName:%s*ImageDataLen:%d"
                     );
          local_490 = local_418;
          local_4b8 = 0xffffffffffffffff;
          do {
            local_4b8 = local_4b8 + 1;
          } while (local_490[local_4b8] != '\0');
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                    (param_3,local_418,local_4b8);
        }
      }
    }
  }
  local_4a8 = local_4d8;
  FUN_180016480((longlong)param_2);
  return local_4a8;
}

